using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Clever.Model.BaseVM;

internal class BaseModel : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler PropertyChanged;

	public static event PropertyChangedEventHandler StaticPropertyChanged;

	public void OnPropertyChanged([CallerMemberName] string propertyName = "")
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private static void OnStaticPropertyChanged(string propertyName)
	{
		BaseModel.StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(propertyName));
	}
}
