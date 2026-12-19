using Clever.ViewModel;

namespace Clever.Model.Utils;

internal class SystemMessage
{
	public string ToNameNull => MainWindowVM.GetLocalization["dToNameNull"];

	public string ToNameUndersgore => MainWindowVM.GetLocalization["dToNameUndersgore"];

	public string ToNameNumber => MainWindowVM.GetLocalization["dToNameNumber"];

	public string ToNameRegex => MainWindowVM.GetLocalization["dToNameRegex1"] + "\n" + MainWindowVM.GetLocalization["dToNameRegex2"];

	public string ToNameLength => MainWindowVM.GetLocalization["dToNameLength1"] + "\n" + MainWindowVM.GetLocalization["dToNameLength2"];
}
