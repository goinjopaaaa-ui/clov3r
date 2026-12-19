using System;
using System.Windows.Input;

namespace Clever.ViewModel.BaseVM;

public class RelayCommand : ICommand
{
	private Action<object> _action;

	private bool _canExecute;

	public event EventHandler CanExecuteChanged;

	public RelayCommand(Action<object> action, bool canExecute)
	{
		_action = action;
		_canExecute = canExecute;
	}

	public bool CanExecute(object parameter)
	{
		return _canExecute;
	}

	public void Execute(object parameter)
	{
		_action(parameter);
	}
}
