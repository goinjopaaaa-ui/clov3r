using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

using Clever.AI;

namespace Clever.View.Controls.Menu;

public partial class TextEditorMenu : UserControl, IComponentConnector
{
	public TextEditorMenu()
	{
		InitializeComponent();
		gotoLineText.Text = AiText.GotoLineMenu;
		askAiText.Text = AiText.AskAboutMenu;
	}

}