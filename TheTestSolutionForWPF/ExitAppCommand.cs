using System.Windows;
using System.Windows.Input;

namespace TheTestSolutionForWPF;

class ExitAppCommand : ICommand
{
    public event EventHandler? CanExecuteChanged;
    public static ExitAppCommand Instance { get; } = new ExitAppCommand();
    private ExitAppCommand()
    {
    }
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter)
    {
        Application.Current.Shutdown();
    }
}