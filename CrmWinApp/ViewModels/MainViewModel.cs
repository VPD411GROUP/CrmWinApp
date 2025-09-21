using CrmWinApp.Data;
using CrmWinApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using System.Linq;
using System.Windows.Forms;

namespace CrmWinApp.ViewModels
{
    /*ViewModel для Main окна. Реализует интерфейс INotifyPropertyChanged
     * для реализации подписки на события */
    public class MainViewModel : INotifyPropertyChanged
    {
        // Коллекция клиентов. BindingList автоматически уведомляет UI об изменениях.
        private BindingList<Customer> _customers;

        // Поле для репозитория
        private readonly CustomerRepository _repository;

        // Поле для поиска
        private string _searchTerm;

        public BindingList<Customer> Customers
        {
            get => _customers;
            set
            {
                _customers = value;
                OnPropertyChanged(nameof(Customers));
            }
        }

        // Выбранный клиент для детального просмотра/редактирования.
        private Customer _selectedCustomer;
        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                _selectedCustomer = value;
                OnPropertyChanged(nameof(Customers));
            }
        }

        // Инициализация поля для поиска
        public string SearchTerm
        {
            get => _searchTerm;
            set { _searchTerm = value; OnPropertyChanged(nameof(SearchTerm)); }
        }

        // Добавляем свойства-команды для сохранения и удаления Customers
        public ICommand SaveCustomerCommand { get; }
        public ICommand DeleteCustomerCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ClearSearchCommand { get; }

        // Событие для запроса отображения сообщений
        public event Action<string> ShowMessage;

        // Конструктор
        public MainViewModel()
        {

            // Задаем тестовые значения
            Customers = new BindingList<Customer>();

            // Передаем в делегат ссылку на метод SaveCustomer
            SaveCustomerCommand = new RelayCommand(_ =>  SaveCustomer(),
                                                   _ => SelectedCustomer != null);

            // Передаем в делегат ссылку на метод DeleteCustomer
            DeleteCustomerCommand = new RelayCommand(_ => DeleteCustomer(),
                                                     _ => SelectedCustomer != null);
        }

        /* Реализуем методы, которые вызываются командами */

        // Метод для сохранения Customer
        private void SaveCustomer()
        {
            // Валидация ввода
            if (string.IsNullOrWhiteSpace(SelectedCustomer.Name))
            {
                MessageBox.Show("Название не может быть пустым!");
                return;
            }

            // Если Customer выбран
            if (SelectedCustomer.Id == 0)
            {
                SelectedCustomer.Id = Customers.Max(c => c.Id) + 1;
                // Customers.Add() уже произошло в кнопке "Добавить" на форме
            }
            // ТЕСТ. НИКОГДА ТАК НЕ ДЕЛАТЬ!!
            MessageBox.Show($"Клиент {SelectedCustomer.ContactName} сохранен!"); 
        }

        // Метод для удаления Customer
        private void DeleteCustomer()
        {
            if (SelectedCustomer != null)
            {
                Customers.Remove(SelectedCustomer);
                SelectedCustomer = null; // Сбрасываем значение 
            }
        }

        /* Реализация интерфейса INotifyPropertyChanged для уведомления
         * UI об изменении свойства*/
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
