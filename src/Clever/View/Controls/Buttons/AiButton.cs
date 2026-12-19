using System.Windows;
using System.Windows.Controls;
using Clever.AI;

namespace Clever.View.Controls.Buttons;

public partial class AiButton : UserControl
{
	public AiButton()
	{
		InitializeComponent();
		aiButtonText.Text = AiText.Pick("Спросить ИИ-помощника", "Запитати ШІ-помічника", "Ask the AI assistant");
		aiButton.ToolTip = AiText.Pick("Открыть бесплатного ИИ-помощника по справке Clov3r", "Відкрити безкоштовного ШІ-помічника за довідкою Clov3r", "Open the free Clov3r help AI assistant");
	}

	private void AiButton_Click(object sender, RoutedEventArgs e)
	{
		AiChatWindow.ShowWindow();
	}
}
