using System;
using System.Windows.Input;

namespace CrmWinApp
{
    // Класс для привязки обработчиков (кнопок) к определенным событиям
    public class RelayCommand : ICommand
    {
        // Делегат, возврающий void. Отвечает за исполнение команды.
        private readonly Action<object> _execute;
        // Делегат, возвращающий bool. Отвечает за то, может ли исполниться команда.
        private readonly Predicate<object> _canExecute;

        // Конструктор, инициализирующий значения для делегатов.
        public RelayCommand(Action<object> execute, Predicate<object> canExecute)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        // Обработчик, отвечающий за изменения состояния canExecute
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value;}
        }

        // Метод, возвращающий значение canExecute
        public bool CanExecute(object parameter) => _canExecute == null || 
                                                    _canExecute(parameter);

        // Метод, с помощью которого мы можем провести Execute
        public void Execute(object parameter) => _execute(parameter);
    }
}