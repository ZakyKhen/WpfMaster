// ╔══════════════════════════════════════════════════════════╗
// ║  RelayCommand.cs — מימוש ICommand                        ║
// ║  תפקיד: מאפשר חיבור פעולות ב-ViewModel לכפתורים ב-XAML ║
// ║  הערה: קובץ זה מוכן — אל תשנה אותו                     ║
// ║  ראה שיעור 5.2 — ICommand + RelayCommand                ║
// ╚══════════════════════════════════════════════════════════╝

using System.Windows.Input;

namespace YourApp.Wpf.Helpers
{
    /// <summary>מימוש ICommand גנרי לשימוש חוזר בכל ViewModel</summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute    = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object? parameter) => _execute();

        /// <summary>קרא לפונקציה זו כדי לאלץ עדכון מצב הכפתור (Disabled/Enabled)</summary>
        public void RaiseCanExecuteChanged() =>
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>גרסה גנרית של RelayCommand עם פרמטר מסוג T</summary>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T?> _execute;
        private readonly Func<T?, bool>? _canExecute;

        public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
        {
            _execute    = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) =>
            _canExecute?.Invoke(parameter is T t ? t : default) ?? true;

        public void Execute(object? parameter) =>
            _execute(parameter is T t ? t : default);

        public void RaiseCanExecuteChanged() =>
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
