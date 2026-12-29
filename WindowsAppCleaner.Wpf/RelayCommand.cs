using System;
using System.Windows.Input;

public class RelayCommand : ICommand
{
    private readonly Action actions;

    public RelayCommand(Action actions)
    {
        this.actions = actions;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return true;
    }

    public void Execute(object? parameter)
    {
        actions.Invoke();
    }
}
