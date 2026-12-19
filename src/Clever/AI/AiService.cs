using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Clever.AI;

internal sealed class ChatTurn
{
	public string Role;

	public string Text;

	public ChatTurn(string role, string text)
	{
		Role = role;
		Text = text;
	}
}

internal sealed class AiReply
{
	public bool Ok;

	public bool Cancelled;

	public string Text = "";

	public string Error = "";

	public static AiReply Success(string text)
	{
		return new AiReply
		{
			Ok = true,
			Text = text
		};
	}

	public static AiReply Fail(string error)
	{
		return new AiReply
		{
			Ok = false,
			Error = error
		};
	}
}

internal static class AiService
{
	private static readonly HttpClient Http = CreateClient();

	private static readonly JavaScriptSerializer Json = new JavaScriptSerializer
	{
		MaxJsonLength = int.MaxValue,
		RecursionLimit = 200
	};

	private static HttpClient CreateClient()
	{
		try
		{
			ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		}
		catch
		{
		}
		HttpClient c = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(100)
		};
		c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Clov3rAI/1.0");
		return c;
	}

	public static async Task<AiReply> AskAsync(AiSettings s, IList<ChatTurn> history, string systemPrompt, string userPrompt, CancellationToken ct)
	{
		try
		{
			switch (AiSettings.NormalizeProvider(s.Provider))
			{
			case "ollama":
				return await AskOpenAiCompatible(s, "ollama", history, systemPrompt, userPrompt, ct);
			case "openai":
				return await AskOpenAiCompatible(s, "openai", history, systemPrompt, userPrompt, ct);
			case "gemini":
				return await AskGemini(s, history, systemPrompt, userPrompt, ct);
			default:
				return await AskPollinations(s, history, systemPrompt, userPrompt, ct);
			}
		}
		catch (OperationCanceledException)
		{
			if (ct.IsCancellationRequested)
			{
				return new AiReply
				{
					Cancelled = true,
					Error = "cancelled"
				};
			}
			return AiReply.Fail(AiText.Pick("Превышено время ожидания ответа сервера (100 с). Попробуйте ещё раз или выберите офлайн-режим в настройках.", "Перевищено час очікування відповіді сервера (100 с). Спробуйте ще раз або виберіть офлайн-режим у налаштуваннях.", "The server response timed out (100 s). Try again or switch to offline mode in settings."));
		}
		catch (Exception ex)
		{
			return AiReply.Fail(DescribeException(s.Provider, ex));
		}
	}

	private static string DescribeException(string provider, Exception ex)
	{
		if (AiSettings.NormalizeProvider(provider) == "ollama")
		{
			return AiText.Pick("Не удалось подключиться к Ollama (" + AiSettings.DefaultBaseUrl("ollama") + "). Убедитесь, что Ollama запущена (команда \"ollama serve\") и модель загружена (например, \"ollama pull llama3.2\").", "Не вдалося підключитися до Ollama (" + AiSettings.DefaultBaseUrl("ollama") + "). Переконайтеся, що Ollama запущена (команда \"ollama serve\") і модель завантажена (наприклад, \"ollama pull llama3.2\").", "Could not connect to Ollama (" + AiSettings.DefaultBaseUrl("ollama") + "). Make sure Ollama is running (\"ollama serve\") and the model is pulled (e.g. \"ollama pull llama3.2\").") + " [" + Short(ex.Message, 120) + "]";
		}
		bool isNetwork = ex is HttpRequestException || ex is WebException || ex.InnerException is WebException || ex.InnerException is System.Net.Sockets.SocketException;
		if (isNetwork)
		{
			return AiText.Pick("Нет связи с сервером ИИ. Проверьте подключение к интернету или выберите офлайн-режим в настройках.", "Немає зв'язку з сервером ШІ. Перевірте підключення до інтернету або виберіть офлайн-режим у налаштуваннях.", "Cannot reach the AI server. Check your internet connection or switch to offline mode in settings.") + " [" + Short(ex.Message, 120) + "]";
		}
		return ex.Message;
	}

	private static async Task<AiReply> AskPollinations(AiSettings s, IList<ChatTurn> history, string systemPrompt, string userPrompt, CancellationToken ct)
	{
		string model = string.IsNullOrWhiteSpace(s.Model) ? AiSettings.DefaultModel("pollinations") : s.Model.Trim();
		const string endpoint = "https://text.pollinations.ai/openai";
		List<object> msgs = new List<object>();
		if (!string.IsNullOrWhiteSpace(systemPrompt))
		{
			msgs.Add(new Dictionary<string, object>
			{
				{ "role", "system" },
				{ "content", systemPrompt }
			});
		}
		AddHistory(msgs, history, 4);
		msgs.Add(new Dictionary<string, object>
		{
			{ "role", "user" },
			{ "content", userPrompt }
		});
		Dictionary<string, object> body = new Dictionary<string, object>
		{
			{ "model", model },
			{ "messages", msgs },
			{ "stream", false },
			{ "temperature", 0.3 },
			{ "referrer", "clov3r" }
		};
		string payload = Json.Serialize(body);
		AiReply last = null;
		// The anonymous Pollinations service occasionally rejects a request with 400/5xx
		// while an upstream model is restarting; one quick retry helps in that case.
		for (int attempt = 0; attempt < 2; attempt++)
		{
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, endpoint);
			req.Content = new StringContent(payload, Encoding.UTF8, "application/json");
			using HttpResponseMessage resp = await Http.SendAsync(req, HttpCompletionOption.ResponseContentRead, ct).ConfigureAwait(false);
			string text = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
			if (!resp.IsSuccessStatusCode)
			{
				int code = (int)resp.StatusCode;
				last = AiReply.Fail(DescribeHttpError("pollinations", code, text));
				if (attempt == 0 && (code == 400 || code >= 500))
				{
					await Task.Delay(1200, ct).ConfigureAwait(false);
					continue;
				}
				return last;
			}
			string content = (text ?? "").Trim();
			if (content.StartsWith("{"))
			{
				string parsed = ExtractOpenAiContent(content);
				if (!string.IsNullOrWhiteSpace(parsed))
				{
					return AiReply.Success(parsed.Trim());
				}
				if (Dig(Json.DeserializeObject(content) as Dictionary<string, object>, "error") != null)
				{
					return AiReply.Fail(DescribeHttpError("pollinations", 400, content));
				}
			}
			if (!string.IsNullOrWhiteSpace(content))
			{
				return AiReply.Success(content);
			}
			return AiReply.Fail(AiText.Pick("Сервис Pollinations вернул пустой ответ. ", "Сервіс Pollinations повернув порожню відповідь. ", "Pollinations returned an empty response. "));
		}
		return last ?? AiReply.Fail(AiText.Pick("Сервис Pollinations временно недоступен.", "Сервіс Pollinations тимчасово недоступний.", "Pollinations is temporarily unavailable."));
	}

	private static async Task<AiReply> AskOpenAiCompatible(AiSettings s, string provider, IList<ChatTurn> history, string systemPrompt, string userPrompt, CancellationToken ct)
	{
		string baseUrl = string.IsNullOrWhiteSpace(s.BaseUrl) ? AiSettings.DefaultBaseUrl(provider) : s.BaseUrl.Trim();
		baseUrl = baseUrl.TrimEnd('/');
		string model = string.IsNullOrWhiteSpace(s.Model) ? AiSettings.DefaultModel(provider) : s.Model.Trim();
		if (provider == "openai" && string.IsNullOrWhiteSpace(s.ApiKey))
		{
			return AiReply.Fail(AiText.Pick("Не указан API-ключ. Откройте настройки ИИ и введите ключ (или выберите бесплатный Pollinations / локальную Ollama).", "Не вказано API-ключ. Відкрийте налаштування ШІ та введіть ключ (або виберіть безкоштовний Pollinations / локальну Ollama).", "No API key specified. Open AI settings and enter a key (or choose free Pollinations / local Ollama)."));
		}
		string url = baseUrl + "/chat/completions";
		List<object> msgs = new List<object>();
		msgs.Add(new Dictionary<string, object>
		{
			{ "role", "system" },
			{ "content", systemPrompt }
		});
		AddHistory(msgs, history, 8);
		msgs.Add(new Dictionary<string, object>
		{
			{ "role", "user" },
			{ "content", userPrompt }
		});
		Dictionary<string, object> body = new Dictionary<string, object>
		{
			{ "model", model },
			{ "messages", msgs },
			{ "stream", false },
			{ "temperature", 0.3 }
		};
		using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, url);
		req.Content = new StringContent(Json.Serialize(body), Encoding.UTF8, "application/json");
		if (!string.IsNullOrWhiteSpace(s.ApiKey))
		{
			req.Headers.TryAddWithoutValidation("Authorization", "Bearer " + s.ApiKey.Trim());
		}
		using HttpResponseMessage resp = await Http.SendAsync(req, HttpCompletionOption.ResponseContentRead, ct).ConfigureAwait(false);
		string text = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
		if (!resp.IsSuccessStatusCode)
		{
			return AiReply.Fail(DescribeHttpError(provider, (int)resp.StatusCode, text));
		}
		string content = ExtractOpenAiContent(text);
		if (string.IsNullOrWhiteSpace(content))
		{
			return AiReply.Fail(AiText.Pick("Сервер вернул пустой ответ. ", "Сервер повернув порожню відповідь. ", "The server returned an empty response. ") + Short(text, 200));
		}
		return AiReply.Success(content.Trim());
	}

	private static void AddHistory(List<object> msgs, IList<ChatTurn> history, int maxTurns)
	{
		if (history == null || history.Count == 0)
		{
			return;
		}
		int start = Math.Max(0, history.Count - maxTurns);
		for (int i = start; i < history.Count; i++)
		{
			ChatTurn t = history[i];
			if (t != null && !string.IsNullOrWhiteSpace(t.Text))
			{
				msgs.Add(new Dictionary<string, object>
				{
					{ "role", t.Role },
					{ "content", t.Text }
				});
			}
		}
	}

	private static async Task<AiReply> AskGemini(AiSettings s, IList<ChatTurn> history, string systemPrompt, string userPrompt, CancellationToken ct)
	{
		if (string.IsNullOrWhiteSpace(s.ApiKey))
		{
			return AiReply.Fail(AiText.Pick("Не указан API-ключ Google Gemini. Получите бесплатный ключ в Google AI Studio и вставьте его в настройках ИИ.", "Не вказано API-ключ Google Gemini. Отримайте безкоштовний ключ у Google AI Studio та вставте його в налаштуваннях ШІ.", "No Google Gemini API key specified. Get a free key in Google AI Studio and paste it into AI settings."));
		}
		string model = string.IsNullOrWhiteSpace(s.Model) ? AiSettings.DefaultModel("gemini") : s.Model.Trim();
		if (model.StartsWith("models/", StringComparison.OrdinalIgnoreCase))
		{
			model = model.Substring(7);
		}
		string url = "https://generativelanguage.googleapis.com/v1beta/models/" + Uri.EscapeDataString(model) + ":generateContent?key=" + Uri.EscapeDataString(s.ApiKey.Trim());
		List<object> contents = new List<object>();
		if (history != null)
		{
			int start = Math.Max(0, history.Count - 8);
			for (int i = start; i < history.Count; i++)
			{
				ChatTurn t = history[i];
				if (t != null && !string.IsNullOrWhiteSpace(t.Text))
				{
					contents.Add(GeminiContent(t.Role == "assistant" ? "model" : "user", t.Text));
				}
			}
		}
		contents.Add(GeminiContent("user", userPrompt));
		Dictionary<string, object> body = new Dictionary<string, object>
		{
			{ "system_instruction", GeminiContent("", systemPrompt) },
			{ "contents", contents },
			{
				"generationConfig",
				new Dictionary<string, object> { { "temperature", 0.3 } }
			}
		};
		using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, url);
		req.Content = new StringContent(Json.Serialize(body), Encoding.UTF8, "application/json");
		using HttpResponseMessage resp = await Http.SendAsync(req, HttpCompletionOption.ResponseContentRead, ct).ConfigureAwait(false);
		string text = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
		if (!resp.IsSuccessStatusCode)
		{
			return AiReply.Fail(DescribeHttpError("gemini", (int)resp.StatusCode, text));
		}
		string content = ExtractGeminiContent(text);
		if (string.IsNullOrWhiteSpace(content))
		{
			return AiReply.Fail(AiText.Pick("Gemini вернул пустой ответ. ", "Gemini повернув порожню відповідь. ", "Gemini returned an empty response. ") + Short(text, 200));
		}
		return AiReply.Success(content.Trim());
	}

	private static Dictionary<string, object> GeminiContent(string role, string text)
	{
		Dictionary<string, object> d = new Dictionary<string, object>();
		if (role.Length > 0)
		{
			d["role"] = role;
		}
		d["parts"] = new object[1]
		{
			new Dictionary<string, object> { { "text", text } }
		};
		return d;
	}

	private static string ExtractOpenAiContent(string json)
	{
		try
		{
			Dictionary<string, object> root = Json.DeserializeObject(json) as Dictionary<string, object>;
			if (root == null)
			{
				return null;
			}
			object[] choices = Dig(root, "choices") as object[];
			if (choices == null || choices.Length == 0)
			{
				return null;
			}
			Dictionary<string, object> first = choices[0] as Dictionary<string, object>;
			Dictionary<string, object> msg = Dig(first, "message") as Dictionary<string, object>;
			object content = Dig(msg, "content");
			if (content is string s)
			{
				return s;
			}
			if (content is object[] arr)
			{
				StringBuilder sb = new StringBuilder();
				foreach (object part in arr)
				{
					Dictionary<string, object> pd = part as Dictionary<string, object>;
					if (Dig(pd, "text") is string ts)
					{
						sb.Append(ts);
					}
				}
				return sb.ToString();
			}
			// Some endpoints return "text" directly.
			return Dig(first, "text") as string;
		}
		catch
		{
			return null;
		}
	}

	private static string ExtractGeminiContent(string json)
	{
		try
		{
			Dictionary<string, object> root = Json.DeserializeObject(json) as Dictionary<string, object>;
			object[] cands = Dig(root, "candidates") as object[];
			if (cands == null || cands.Length == 0)
			{
				return null;
			}
			Dictionary<string, object> first = cands[0] as Dictionary<string, object>;
			Dictionary<string, object> content = Dig(first, "content") as Dictionary<string, object>;
			object[] parts = Dig(content, "parts") as object[];
			if (parts == null)
			{
				return null;
			}
			StringBuilder sb = new StringBuilder();
			foreach (object part in parts)
			{
				if (Dig(part as Dictionary<string, object>, "text") is string ts)
				{
					sb.Append(ts);
				}
			}
			return sb.ToString();
		}
		catch
		{
			return null;
		}
	}

	private static object Dig(object node, params object[] path)
	{
		object cur = node;
		foreach (object key in path)
		{
			if (cur == null)
			{
				return null;
			}
			if (key is string sk)
			{
				Dictionary<string, object> d = cur as Dictionary<string, object>;
				if (d == null || !d.TryGetValue(sk, out cur))
				{
					return null;
				}
			}
			else if (key is int idx)
			{
				object[] arr = cur as object[];
				if (arr == null || idx < 0 || idx >= arr.Length)
				{
					return null;
				}
				cur = arr[idx];
			}
		}
		return cur;
	}

	private static string ExtractServerMessage(string body)
	{
		if (string.IsNullOrWhiteSpace(body))
		{
			return "";
		}
		string trimmed = body.Trim();
		if (trimmed.StartsWith("{") || trimmed.StartsWith("["))
		{
			try
			{
				Dictionary<string, object> root = Json.DeserializeObject(trimmed) as Dictionary<string, object>;
				object err = Dig(root, "error");
				if (err is string es && es.Length > 0)
				{
					return Short(es, 220);
				}
				Dictionary<string, object> ed = err as Dictionary<string, object>;
				if (Dig(ed, "message") is string em && em.Length > 0)
				{
					string code = Dig(ed, "code") as string ?? Dig(ed, "status") as string ?? "";
					return Short((code.Length > 0 ? code + ": " : "") + em, 240);
				}
				if (Dig(root, "message") is string m1 && m1.Length > 0)
				{
					return Short(m1, 220);
				}
				if (Dig(root, "detail") is string d1 && d1.Length > 0)
				{
					return Short(d1, 220);
				}
			}
			catch
			{
			}
		}
		return Short(trimmed.Replace("\r", " ").Replace("\n", " "), 200);
	}

	private static string DescribeHttpError(string provider, int status, string body)
	{
		string server = ExtractServerMessage(body);
		string suffix = (server.Length > 0) ? (" [" + server + "]") : "";
		bool limit = status == 429 || status == 402 || server.IndexOf("limit", StringComparison.OrdinalIgnoreCase) >= 0 || server.IndexOf("quota", StringComparison.OrdinalIgnoreCase) >= 0 || body.IndexOf("FREE_LIMIT", StringComparison.OrdinalIgnoreCase) >= 0;
		if (provider == "pollinations" && limit)
		{
			return AiText.Pick("Бесплатный лимит Pollinations исчерпан (1 ответ в 45 секунд на сеть). Подождите ~40 секунд или выберите другого провайдера в настройках (Ollama — без лимитов).", "Безкоштовний ліміт Pollinations вичерпано (1 відповідь за 45 секунд на мережу). Зачекайте ~40 секунд або виберіть іншого провайдера в налаштуваннях (Ollama — без лімітів).", "Pollinations free limit reached (1 reply per 45 seconds per network). Wait ~40 seconds or choose another provider in settings (Ollama has no limits).") + suffix;
		}
		if (limit)
		{
			return AiText.Pick("Превышен лимит запросов к серверу ИИ (HTTP " + status + "). Подождите немного и повторите.", "Перевищено ліміт запитів до сервера ШІ (HTTP " + status + "). Зачекайте трохи і повторіть.", "AI server rate limit exceeded (HTTP " + status + "). Wait a bit and try again.") + suffix;
		}
		if (status == 401 || status == 403)
		{
			return AiText.Pick("Ошибка авторизации (HTTP " + status + "). Проверьте API-ключ в настройках ИИ.", "Помилка авторизації (HTTP " + status + "). Перевірте API-ключ у налаштуваннях ШІ.", "Authorization error (HTTP " + status + "). Check the API key in AI settings.") + suffix;
		}
		if (status == 404)
		{
			return AiText.Pick("Адрес API или модель не найдены (HTTP 404). Проверьте Base URL и название модели в настройках ИИ.", "Адресу API або модель не знайдено (HTTP 404). Перевірте Base URL і назву моделі в налаштуваннях ШІ.", "API URL or model not found (HTTP 404). Check the Base URL and model name in AI settings.") + suffix;
		}
		if (status == 400 || status == 422)
		{
			return AiText.Pick("Сервер отклонил запрос (HTTP " + status + "). Проверьте название модели и настройки.", "Сервер відхилив запит (HTTP " + status + "). Перевірте назву моделі та налаштування.", "The server rejected the request (HTTP " + status + "). Check the model name and settings.") + suffix;
		}
		if (status >= 500)
		{
			return AiText.Pick("Сервер ИИ временно недоступен (HTTP " + status + "). Попробуйте позже.", "Сервер ШІ тимчасово недоступний (HTTP " + status + "). Спробуйте пізніше.", "The AI server is temporarily unavailable (HTTP " + status + "). Try again later.") + suffix;
		}
		return AiText.Pick("Ошибка запроса к серверу ИИ (HTTP " + status + ").", "Помилка запиту до сервера ШІ (HTTP " + status + ").", "AI server request failed (HTTP " + status + ").") + suffix;
	}

	private static string Short(string text, int max)
	{
		if (string.IsNullOrEmpty(text))
		{
			return "";
		}
		string s = text.Trim();
		if (s.Length <= max)
		{
			return s;
		}
		return s.Substring(0, max) + "...";
	}
}
