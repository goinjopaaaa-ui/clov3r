using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Clever.CommonData;
using Clever.Model.Utils;
using Clever.ViewModel;

namespace Clever.AI;

public partial class AiChatWindow : Window
{
	private sealed class SendResult
	{
		public bool Cancelled;

		public string Text = "";

		public string Note;

		public List<HelpHit> Hits;

		public string Provider = "offline";
	}

	private static AiChatWindow _instance;

	private static readonly string[] ProviderIds = new string[5] { "offline", "pollinations", "ollama", "openai", "gemini" };

	private readonly HelpKnowledgeBase _kb = new HelpKnowledgeBase();

	private readonly List<ChatTurn> _history = new List<ChatTurn>();

	private readonly Dictionary<string, RadioButton> _providerRadios = new Dictionary<string, RadioButton>();

	private AiSettings _settings;

	private CancellationTokenSource _cts;

	private bool _busy;

	private string _selectedProvider = "offline";

	private bool _reloading;

	private Border _thinkingBubble;

	private int _session;

	private static readonly Brush UserBubbleBg = ThemeManager.Brush("ai_user_bubble");

	private static readonly Brush UserBubbleBorder = ThemeManager.Brush("ai_user_bubble_border");

	private static readonly Brush AssistantBubbleBg = ThemeManager.Brush("ai_assistant_bubble");

	private static readonly Brush AssistantBubbleBorder = ThemeManager.Brush("ai_assistant_bubble_border");

	private static readonly Brush UserLabelBrush = ThemeManager.Brush("ai_user_label");

	private static readonly Brush AssistantLabelBrush = ThemeManager.Brush("ai_assistant_label");

	private static readonly Brush MainTextBrush = ThemeManager.Brush("ai_main_text");

	private static readonly Brush UserTextBrush = ThemeManager.Brush("ai_user_text");

	private static readonly Brush NoteBrush = ThemeManager.Brush("ai_note");

	private static readonly Brush MetaBrush = ThemeManager.Brush("ai_meta");

	private static readonly Brush ExcerptBg = ThemeManager.Brush("ai_excerpt_bg");

	private static readonly Brush ExcerptBorder = ThemeManager.Brush("ai_excerpt_border");

	private static readonly Brush ExcerptText = ThemeManager.Brush("ai_excerpt_text");

	public static void RefreshSettingsFromDisk()
	{
		if (_instance != null)
		{
			try
			{
				_instance.ReloadSettings();
			}
			catch
			{
			}
		}
	}

	private void ReloadSettings()
	{
		_settings = AiSettings.Load();
		_selectedProvider = AiSettings.NormalizeProvider(_settings.Provider);
		_reloading = true;
		try
		{
			foreach (KeyValuePair<string, RadioButton> providerRadio in _providerRadios)
			{
				providerRadio.Value.IsChecked = string.Equals(providerRadio.Key, _selectedProvider, StringComparison.OrdinalIgnoreCase);
			}
		}
		finally
		{
			_reloading = false;
		}
		ApplyProviderFields();
		includeCodeCheck.IsChecked = _settings.IncludeCode;
		UpdateStatus(0);
	}

	public static void ShowWindow()
	{
		if (_instance != null)
		{
			try
			{
				if (_instance.WindowState == WindowState.Minimized)
				{
					_instance.WindowState = WindowState.Normal;
				}
				_instance.Activate();
				_instance.FocusInput();
				return;
			}
			catch
			{
				_instance = null;
			}
		}
		AiChatWindow win = new AiChatWindow();
		_instance = win;
		MainWindow main = MainWindow.GetContext;
		if (main != null && main.IsVisible)
		{
			win.Owner = main;
			win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
		}
		else
		{
			win.WindowStartupLocation = WindowStartupLocation.CenterScreen;
		}
		win.Closed += delegate
		{
			if (_instance == win)
			{
				_instance = null;
			}
		};
		win.Show();
	}

	public static void AskAbout(string code)
	{
		ShowWindow();
		if (_instance != null)
		{
			_instance.Dispatcher.BeginInvoke(new Action(delegate
			{
				if (_instance != null)
				{
					_instance.PrepareAskAbout(code);
				}
			}));
		}
	}

	private void PrepareAskAbout(string code)
	{
		string snippet = (code ?? "").Trim();
		if (snippet.Length > 4000)
		{
			snippet = snippet.Substring(0, 4000) + "\n...";
		}
		inputBox.Text = (snippet.Length == 0) ? AiText.AskAboutNoSelection : (AiText.AskAboutPrompt + "\n\n" + snippet);
		inputBox.CaretIndex = inputBox.Text.Length;
		FocusInput();
	}

	private void FocusInput()
	{
		try
		{
			inputBox.Focus();
			Keyboard.Focus(inputBox);
		}
		catch
		{
		}
	}

	public AiChatWindow()
	{
		InitializeComponent();
		_settings = AiSettings.Load();
		_selectedProvider = AiSettings.NormalizeProvider(_settings.Provider);
		ApplyLocalization();
		SetupProviders();
		ApplyProviderFields();
		includeCodeCheck.IsChecked = _settings.IncludeCode;
		UpdateStatus(0);
		AddWelcome();
		Loaded += delegate
		{
			FocusInput();
		};
	}

	private void ApplyLocalization()
	{
		base.Title = AiText.WindowTitle;
		headerTitle.Text = AiText.HeaderTitle;
		headerSub.Text = AiText.HeaderSub;
		settingsButton.Content = AiText.SettingsButton;
		clearButton.Content = AiText.ClearButton;
		sendButton.Content = AiText.SendButton;
		stopButton.Content = AiText.StopButton;
		includeCodeCheck.Content = AiText.IncludeCode;
		inputTip.Text = AiText.InputHint;
		providerFieldLabel.Text = AiText.ProviderFieldLabel;
		modelLabel.Text = AiText.ModelLabel;
		baseUrlLabel.Text = AiText.BaseUrlLabel;
		keyLabel.Text = AiText.ApiKeyLabel;
		saveButton.Content = AiText.SaveButton;
		savedText.Text = AiText.SavedText;
	}

	private void SetupProviders()
	{
		providerPanel.Children.Clear();
		_providerRadios.Clear();
		Style style = (Style)FindResource("ChipRadio");
		foreach (string id in ProviderIds)
		{
			RadioButton rb = new RadioButton
			{
				Content = AiText.ProviderName(id),
				Style = style,
				GroupName = "aiProvider",
				Tag = id,
				IsChecked = string.Equals(id, _selectedProvider, StringComparison.OrdinalIgnoreCase)
			};
			rb.Checked += ProviderRadio_Checked;
			_providerRadios[id] = rb;
			providerPanel.Children.Add(rb);
		}
	}

	private void ProviderRadio_Checked(object sender, RoutedEventArgs e)
	{
		if (_reloading)
		{
			return;
		}
		if (sender is RadioButton rb && rb.Tag is string id)
		{
			_selectedProvider = AiSettings.NormalizeProvider(id);
			ApplyProviderFields();
		}
	}

	private void ApplyProviderFields()
	{
		string id = _selectedProvider;
		bool savedThis = string.Equals(AiSettings.NormalizeProvider(_settings.Provider), id, StringComparison.OrdinalIgnoreCase);
		providerHint.Text = AiText.ProviderHint(id);
		modelRow.Visibility = ((id == "offline") ? Visibility.Collapsed : Visibility.Visible);
		urlRow.Visibility = ((id == "ollama" || id == "openai") ? Visibility.Visible : Visibility.Collapsed);
		keyRow.Visibility = ((id == "openai" || id == "gemini") ? Visibility.Visible : Visibility.Collapsed);
		modelBox.Text = ((savedThis && !string.IsNullOrWhiteSpace(_settings.Model)) ? _settings.Model : AiSettings.DefaultModel(id));
		baseUrlBox.Text = ((savedThis && !string.IsNullOrWhiteSpace(_settings.BaseUrl)) ? _settings.BaseUrl : AiSettings.DefaultBaseUrl(id));
		keyBox.Password = (savedThis ? _settings.ApiKey : "");
		savedText.Visibility = Visibility.Collapsed;
	}

	private void SettingsButton_Click(object sender, RoutedEventArgs e)
	{
		settingsPanel.Visibility = ((settingsPanel.Visibility == Visibility.Visible) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void SaveButton_Click(object sender, RoutedEventArgs e)
	{
		string id = _selectedProvider;
		_settings.Provider = id;
		_settings.Model = ((modelRow.Visibility == Visibility.Visible) ? modelBox.Text.Trim() : "");
		_settings.BaseUrl = ((urlRow.Visibility == Visibility.Visible) ? baseUrlBox.Text.Trim() : "");
		_settings.ApiKey = ((keyRow.Visibility == Visibility.Visible) ? keyBox.Password.Trim() : "");
		_settings.IncludeCode = includeCodeCheck.IsChecked == true;
		_settings.Save();
		savedText.Visibility = Visibility.Visible;
		UpdateStatus(0);
	}

	private void IncludeCodeCheck_Click(object sender, RoutedEventArgs e)
	{
		_settings.IncludeCode = includeCodeCheck.IsChecked == true;
		_settings.Save();
	}

	private void ClearButton_Click(object sender, RoutedEventArgs e)
	{
		_session++;
		if (_cts != null)
		{
			try
			{
				_cts.Cancel();
			}
			catch
			{
			}
		}
		_thinkingBubble = null;
		chatPanel.Children.Clear();
		_history.Clear();
		AddWelcome();
		UpdateStatus(0);
	}

	private void InputBox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
		{
			e.Handled = true;
			_ = SendAsync(inputBox.Text);
		}
	}

	private void SendButton_Click(object sender, RoutedEventArgs e)
	{
		_ = SendAsync(inputBox.Text);
	}

	private void StopButton_Click(object sender, RoutedEventArgs e)
	{
		if (_cts != null)
		{
			try
			{
				_cts.Cancel();
			}
			catch
			{
			}
		}
	}

	private void UpdateStatus(int hits)
	{
		statusText.Text = AiText.StatusLine(_settings.Provider, hits);
	}

	private void ScrollToEnd()
	{
		Dispatcher.BeginInvoke(new Action(delegate
		{
			try
			{
				chatScroll.ScrollToEnd();
			}
			catch
			{
			}
		}), System.Windows.Threading.DispatcherPriority.Background);
	}

	private void AddWelcome()
	{
		StackPanel content = new StackPanel();
		content.Children.Add(new TextBlock
		{
			Text = AiText.AssistantLabel,
			FontSize = 11,
			FontWeight = FontWeights.SemiBold,
			Foreground = AssistantLabelBrush,
			Margin = new Thickness(0, 0, 0, 6)
		});
		content.Children.Add(new TextBlock
		{
			Text = AiText.WelcomeText,
			FontSize = 13.5,
			Foreground = MainTextBrush,
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 19.5
		});
		WrapPanel chips = new WrapPanel
		{
			Margin = new Thickness(0, 12, 0, 0),
			Orientation = Orientation.Horizontal
		};
		Style chipStyle = (Style)FindResource("ChipButton");
		foreach (string suggestion in AiText.Suggestions)
		{
			string q = suggestion;
			Button chip = new Button
			{
				Content = q,
				Style = chipStyle
			};
			chip.Click += async delegate
			{
				if (!_busy)
				{
					await SendAsync(q);
				}
			};
			chips.Children.Add(chip);
		}
		content.Children.Add(chips);
		AddAssistantBubble(content, null, null, null);
	}

	private void AddUserBubble(string text)
	{
		Border b = new Border
		{
			Background = UserBubbleBg,
			BorderBrush = UserBubbleBorder,
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(9),
			Padding = new Thickness(12, 8, 12, 9),
			Margin = new Thickness(0, 0, 0, 12),
			HorizontalAlignment = HorizontalAlignment.Right,
			MaxWidth = 640
		};
		StackPanel sp = new StackPanel();
		sp.Children.Add(new TextBlock
		{
			Text = AiText.YouLabel,
			FontSize = 11,
			FontWeight = FontWeights.SemiBold,
			Foreground = UserLabelBrush,
			Margin = new Thickness(0, 0, 0, 3)
		});
		sp.Children.Add(new TextBlock
		{
			Text = text,
			FontSize = 13.5,
			Foreground = UserTextBrush,
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 19.5
		});
		b.Child = sp;
		chatPanel.Children.Add(b);
		ScrollToEnd();
	}

	private void AddAssistantBubble(string text, string note, List<HelpHit> hits, string providerId)
	{
		StackPanel content = new StackPanel();
		Border header = new Border
		{
			Margin = new Thickness(0, 0, 0, 6)
		};
		DockPanel head = new DockPanel();
		string label = AiText.AssistantLabel;
		if (!string.IsNullOrEmpty(providerId))
		{
			label = label + " · " + ProviderTag(providerId);
		}
		TextBlock who = new TextBlock
		{
			Text = label,
			FontSize = 11,
			FontWeight = FontWeights.SemiBold,
			Foreground = AssistantLabelBrush,
			VerticalAlignment = VerticalAlignment.Center
		};
		Button copy = MakeCopyButton(text);
		DockPanel.SetDock(copy, Dock.Right);
		if (text != null)
		{
			head.Children.Add(copy);
			Button apply = MakeApplyButton(text);
			DockPanel.SetDock(apply, Dock.Right);
			head.Children.Add(apply);
		}
		head.Children.Add(who);
		header.Child = head;
		content.Children.Add(header);
		if (!string.IsNullOrEmpty(text))
		{
			content.Children.Add(new TextBlock
			{
				Text = text,
				FontSize = 13.5,
				Foreground = MainTextBrush,
				TextWrapping = TextWrapping.Wrap,
				LineHeight = 19.5
			});
		}
		if (!string.IsNullOrEmpty(note))
		{
			content.Children.Add(new TextBlock
			{
				Text = note,
				FontSize = 12,
				Foreground = NoteBrush,
				TextWrapping = TextWrapping.Wrap,
				LineHeight = 17,
				Margin = new Thickness(0, 9, 0, 0)
			});
		}
		if (hits != null && hits.Count > 0)
		{
			IEnumerable<string> srcItems = hits.Select(h => h.Entry.File + " → " + h.Entry.Title).Distinct();
			content.Children.Add(new TextBlock
			{
				Text = AiText.SourcesLabel + " " + string.Join("; ", srcItems),
				FontSize = 11.5,
				Foreground = MetaBrush,
				TextWrapping = TextWrapping.Wrap,
				Margin = new Thickness(0, 9, 0, 0)
			});
			StackPanel excerpts = new StackPanel
			{
				Visibility = Visibility.Collapsed,
				Margin = new Thickness(0, 7, 0, 0)
			};
			foreach (HelpHit h in hits.Take(3))
			{
				Border card = new Border
				{
					Background = ExcerptBg,
					BorderBrush = ExcerptBorder,
					BorderThickness = new Thickness(1),
					CornerRadius = new CornerRadius(6),
					Padding = new Thickness(10, 7, 10, 8),
					Margin = new Thickness(0, 0, 0, 5)
				};
				card.Child = new TextBlock
				{
					Text = HelpKnowledgeBase.FormatEntryBlock(h.Entry, compact: false),
					FontSize = 12,
					Foreground = ExcerptText,
					TextWrapping = TextWrapping.Wrap,
					LineHeight = 17.5
				};
				excerpts.Children.Add(card);
			}
			Button toggle = new Button
			{
				Content = AiText.ShowExcerptsText,
				Style = (Style)FindResource("LinkButton"),
				HorizontalAlignment = HorizontalAlignment.Left,
				Margin = new Thickness(0, 3, 0, 0)
			};
			toggle.Click += delegate
			{
				bool show = excerpts.Visibility != Visibility.Visible;
				excerpts.Visibility = (show ? Visibility.Visible : Visibility.Collapsed);
				toggle.Content = (show ? AiText.HideExcerptsText : AiText.ShowExcerptsText);
				ScrollToEnd();
			};
			content.Children.Add(toggle);
			content.Children.Add(excerpts);
		}
		AddAssistantBubble(content, note: null, hits: null, providerId: null, fromContent: true);
	}

	private void AddAssistantBubble(StackPanel content, string note, List<HelpHit> hits, string providerId, bool fromContent = true)
	{
		Border b = new Border
		{
			Background = AssistantBubbleBg,
			BorderBrush = AssistantBubbleBorder,
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(9),
			Padding = new Thickness(13, 9, 13, 11),
			Margin = new Thickness(0, 0, 0, 12),
			HorizontalAlignment = HorizontalAlignment.Left,
			MaxWidth = 780
		};
		b.Child = content;
		chatPanel.Children.Add(b);
		ScrollToEnd();
	}

	private Button MakeCopyButton(string text)
	{
		Button btn = new Button
		{
			Content = AiText.CopyButton,
			Style = (Style)FindResource("LinkButton"),
			FontSize = 11,
			Padding = new Thickness(4, 1, 4, 1),
			VerticalAlignment = VerticalAlignment.Center,
			Focusable = false,
			Margin = new Thickness(12, 0, 0, 0)
		};
		btn.Click += delegate
		{
			try
			{
				Clipboard.SetText(text ?? "");
				btn.Content = AiText.CopiedText;
			}
			catch
			{
			}
		};
		return btn;
	}

	private Button MakeApplyButton(string answer)
	{
		Button btn = new Button
		{
			Content = AiText.ApplyButton,
			Style = (Style)FindResource("LinkButton"),
			FontSize = 11,
			Padding = new Thickness(4, 1, 4, 1),
			VerticalAlignment = VerticalAlignment.Center,
			Focusable = false,
			Margin = new Thickness(8, 0, 0, 0)
		};
		System.Windows.Automation.AutomationProperties.SetAutomationId(btn, "aiApplyButton");
		btn.Click += delegate
		{
			ApplyAnswerToEditor(answer);
		};
		return btn;
	}

	private void ApplyAnswerToEditor(string answer)
	{
		try
		{
			string code = AiEditHelper.ExtractCode(answer);
			if (string.IsNullOrWhiteSpace(code))
			{
				AddSystemNoteBubble(AiText.ApplyNoCode);
				return;
			}
			TabItem tab = MainWindowVM.CurrentProgram;
			ProgramData pd = ((tab == null || MainWindowVM.Project == null) ? null : MainWindowVM.Project.GetProgramData(tab));
			ScintillaNET.Scintilla area = pd?.Editor?.TextArea;
			if (pd == null || area == null)
			{
				AddSystemNoteBubble(AiText.ApplyNoProgram);
				return;
			}
			int selStart = area.SelectionStart;
			int selEnd = area.SelectionEnd;
			if (selStart > selEnd)
			{
				int tmp = selStart;
				selStart = selEnd;
				selEnd = tmp;
			}
			int caret = area.CurrentPosition;
			AiApplyWindow dlg = new AiApplyWindow(pd.Name, area.Text ?? "", selStart, selEnd, caret, code)
			{
				Owner = this
			};
			if (dlg.ShowDialog() == true && dlg.Plan != null && AiEditHelper.Apply(pd.Editor, dlg.Plan))
			{
				pd.TextChange = true;
				AddSystemNoteBubble(AiText.ApplyDone(pd.Name));
				try
				{
					area.Focus();
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			AddSystemNoteBubble(ex.Message);
		}
	}

	private void AddThinkingBubble()
	{
		Border b = new Border
		{
			Background = AssistantBubbleBg,
			BorderBrush = AssistantBubbleBorder,
			BorderThickness = new Thickness(1),
			CornerRadius = new CornerRadius(9),
			Padding = new Thickness(13, 8, 13, 9),
			Margin = new Thickness(0, 0, 0, 12),
			HorizontalAlignment = HorizontalAlignment.Left
		};
		b.Child = new TextBlock
		{
			Text = AiText.ThinkingText,
			FontSize = 13,
			FontStyle = FontStyles.Italic,
			Foreground = MetaBrush
		};
		_thinkingBubble = b;
		chatPanel.Children.Add(b);
		ScrollToEnd();
	}

	private void RemoveThinkingBubble()
	{
		if (_thinkingBubble != null)
		{
			chatPanel.Children.Remove(_thinkingBubble);
			_thinkingBubble = null;
		}
	}

	private void AddSystemNoteBubble(string text)
	{
		TextBlock tb = new TextBlock
		{
			Text = text,
			FontSize = 12,
			FontStyle = FontStyles.Italic,
			Foreground = MetaBrush,
			HorizontalAlignment = HorizontalAlignment.Left,
			Margin = new Thickness(2, 0, 0, 12)
		};
		chatPanel.Children.Add(tb);
		ScrollToEnd();
	}

	private static string ProviderTag(string id)
	{
		switch (AiSettings.NormalizeProvider(id))
		{
		case "offline":
			return AiText.Pick("офлайн-справка", "офлайн-довідка", "offline help");
		case "ollama":
			return "Ollama";
		case "openai":
			return "OpenAI API";
		case "gemini":
			return "Gemini";
		default:
			return "Pollinations";
		}
	}

	private static string GetCurrentCode()
	{
		try
		{
			TabItem tab = MainWindowVM.CurrentProgram;
			if (tab == null || MainWindowVM.Project == null)
			{
				return null;
			}
			ProgramData pd = MainWindowVM.Project.GetProgramData(tab);
			string text = pd?.Editor?.TextArea?.Text;
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			if (text.Length > 6000)
			{
				text = text.Substring(0, 6000) + "\n...";
			}
			return text;
		}
		catch
		{
			return null;
		}
	}

	private async Task SendAsync(string rawText)
	{
		string query = (rawText ?? "").Trim();
		if (_busy || query.Length == 0)
		{
			return;
		}
		int session = _session;
		AddUserBubble(query);
		inputBox.Clear();
		_busy = true;
		sendButton.IsEnabled = false;
		stopButton.IsEnabled = true;
		_cts = new CancellationTokenSource();
		CancellationToken ct = _cts.Token;
		SetThinkingStatus();
		AddThinkingBubble();
		string lang = AiText.Lang;
		string helpRoot = AppPaths.HelpDir;
		string code = ((includeCodeCheck.IsChecked == true) ? GetCurrentCode() : null);
		AiSettings snapshot = _settings.Clone();
		List<ChatTurn> historySnapshot = _history.ToList();
		if (historySnapshot.Count > 10)
		{
			historySnapshot = historySnapshot.Skip(historySnapshot.Count - 10).ToList();
		}
		try
		{
			SendResult result = await Task.Run(async delegate
			{
				_kb.EnsureLoaded(helpRoot, lang);
				List<HelpHit> found = _kb.Search(query, 5);
				if (snapshot.Provider == "offline")
				{
					return new SendResult
					{
						Text = AnswerComposer.ComposeOffline(query, found, _kb),
						Hits = found,
						Note = AiText.OfflineNote,
						Provider = "offline"
					};
				}
				string context = _kb.BuildContext(found, 4500);
				string sys = AiText.BuildSystemPrompt(lang, context, code);
				AiReply reply = await AiService.AskAsync(snapshot, historySnapshot, sys, query, ct).ConfigureAwait(false);
				if (reply.Ok && !string.IsNullOrWhiteSpace(reply.Text))
				{
					return new SendResult
					{
						Text = reply.Text,
						Hits = found,
						Note = null,
						Provider = snapshot.Provider
					};
				}
				if (reply.Cancelled)
				{
					return new SendResult
					{
						Cancelled = true,
						Hits = found,
						Provider = snapshot.Provider
					};
				}
				return new SendResult
				{
					Text = AnswerComposer.ComposeOffline(query, found, _kb),
					Hits = found,
					Note = AiText.FallbackNote(AiText.ProviderName(snapshot.Provider), reply.Error ?? ""),
					Provider = "offline"
				};
			}, ct);
			if (session != _session)
			{
				return;
			}
			RemoveThinkingBubble();
			if (result.Cancelled)
			{
				AddSystemNoteBubble(AiText.StopGenerationNote);
				UpdateStatus(result.Hits?.Count ?? 0);
				return;
			}
			string answer = result.Text ?? "";
			AddAssistantBubble(answer, result.Note, result.Hits, result.Provider);
			_history.Add(new ChatTurn("user", query));
			_history.Add(new ChatTurn("assistant", answer));
			if (_history.Count > 20)
			{
				_history.RemoveRange(0, _history.Count - 20);
			}
			UpdateStatus(result.Hits?.Count ?? 0);
		}
		catch (OperationCanceledException)
		{
			if (session == _session)
			{
				RemoveThinkingBubble();
				AddSystemNoteBubble(AiText.StopGenerationNote);
			}
		}
		catch (Exception ex)
		{
			if (session == _session)
			{
				RemoveThinkingBubble();
				AddAssistantBubble(AiText.Pick("Произошла ошибка: ", "Сталася помилка: ", "An error occurred: ") + ex.Message, null, null, "offline");
			}
		}
		finally
		{
			_busy = false;
			sendButton.IsEnabled = true;
			stopButton.IsEnabled = false;
			if (_cts != null)
			{
				_cts.Dispose();
				_cts = null;
			}
		}
	}

	private void SetThinkingStatus()
	{
		statusText.Text = AiText.ThinkingText + " · " + AiText.ProviderName(_settings.Provider);
	}
}
