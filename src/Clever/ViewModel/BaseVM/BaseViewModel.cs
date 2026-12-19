using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Clever.ViewModel.BaseVM;

internal class BaseViewModel : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged([CallerMemberName] string prop = "")
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}
}
