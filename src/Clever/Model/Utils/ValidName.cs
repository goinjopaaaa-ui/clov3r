using System.Text.RegularExpressions;
using Clever.View.Dialogs;

namespace Clever.Model.Utils;

internal class ValidName
{
	public bool Valid(string name)
	{
		bool result = false;
		if (name.Length > 30)
		{
			string toNameLength = new SystemMessage().ToNameLength;
			ShowMessage(toNameLength);
		}
		else if (name == "")
		{
			string toNameNull = new SystemMessage().ToNameNull;
			ShowMessage(toNameNull);
		}
		else if (name[0] == '_')
		{
			string toNameUndersgore = new SystemMessage().ToNameUndersgore;
			ShowMessage(toNameUndersgore);
		}
		else if (name[0] == '0' || name[0] == '1' || name[0] == '2' || name[0] == '3' || name[0] == '4' || name[0] == '5' || name[0] == '6' || name[0] == '7' || name[0] == '8' || name[0] == '9')
		{
			string toNameNumber = new SystemMessage().ToNameNumber;
			ShowMessage(toNameNumber);
		}
		else if (new Regex("[0-9a-zA-Z_]").Matches(name).Count != name.Length)
		{
			string toNameRegex = new SystemMessage().ToNameRegex;
			ShowMessage(toNameRegex);
		}
		else
		{
			result = true;
		}
		return result;
	}

	public string ValidMessage(string name)
	{
		string result = "";
		if (name.Length > 30)
		{
			result = new SystemMessage().ToNameLength;
		}
		else if (name == "")
		{
			result = new SystemMessage().ToNameNull;
		}
		else if (name[0] == '_')
		{
			result = new SystemMessage().ToNameUndersgore;
		}
		else if (name[0] == '0' || name[0] == '1' || name[0] == '2' || name[0] == '3' || name[0] == '4' || name[0] == '5' || name[0] == '6' || name[0] == '7' || name[0] == '8' || name[0] == '9')
		{
			result = new SystemMessage().ToNameNumber;
		}
		else if (new Regex("[0-9a-zA-Z_]").Matches(name).Count != name.Length)
		{
			result = new SystemMessage().ToNameRegex;
		}
		return result;
	}

	private void ShowMessage(string message)
	{
		new NameValidator(message).ShowDialog();
	}
}
