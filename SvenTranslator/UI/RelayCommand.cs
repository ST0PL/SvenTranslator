using System.Windows.Input;

namespace SvenTranslator.UI
{
    internal class RelayCommand : ICommand
    {

        private Action<object?> _action;
        private Func<object?, bool>? _canExecute;

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
        public RelayCommand(Action<object?> action, Func<object?, bool>? canExecute = null)
        {
            _action = action;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
            => _canExecute?.Invoke(parameter) ?? true;

        public void Execute(object? parameter)
            => _action?.Invoke(parameter);
    }
}
