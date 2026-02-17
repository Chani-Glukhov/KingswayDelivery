using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PL; // Namespace declaration for the PL project or module

/// <summary>
/// RelayCommand is a helper class used in WPF/MVVM.
/// It implements ICommand and allows binding UI actions (like button clicks)
/// to methods in the ViewModel.
/// </summary>
public class RelayCommand : ICommand
{
    /// <summary>
    /// Stores the action that will be executed when the command runs.
    /// </summary>
    private readonly Action<object> _execute;

    /// <summary>
    /// Stores the function that checks whether the command is allowed to run.
    /// If null, the command can always execute.
    /// </summary>
    private readonly Func<object, bool> _canExecute;

    /// <summary>
    /// Creates a new RelayCommand.
    /// </summary>
    /// <param name="execute">
    /// The action to perform when the command is executed.
    /// </param>
    /// <param name="canExecute">
    /// Optional function that returns true if the command can execute.
    /// </param>
    public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
    {
        _execute = execute;       // Save the execution logic
        _canExecute = canExecute; // Save the execution condition (if any)
    }

    /// <summary>
    /// Determines whether the command can be executed.
    /// </summary>
    /// <param name="parameter">
    /// Optional parameter passed from the UI.
    /// </param>
    /// <returns>
    /// True if the command can run, otherwise false.
    /// </returns>
    public bool CanExecute(object parameter) =>
        _canExecute == null || _canExecute(parameter);

    /// <summary>
    /// Executes the command logic.
    /// </summary>
    /// <param name="parameter">
    /// Optional parameter passed from the UI.
    /// </param>
    public void Execute(object parameter) =>
        _execute(parameter);

    /// <summary>
    /// Event used by WPF to know when to re-check CanExecute.
    /// This automatically enables or disables UI controls like buttons.
    /// </summary>
    public event EventHandler CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }
}