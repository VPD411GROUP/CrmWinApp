using CrmWinApp.Models;
using CrmWinApp.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CrmWinApp
{
    public partial class MainForm : Form
    {
        // Ссылка на наш ViewModel
        private MainViewModel _viewModel;
        private BindingSource _customerBindingSource;
        public MainForm()
        {
            InitializeComponent();
            // Инициализируем ViewModel
            _viewModel = new MainViewModel();
            _customerBindingSource = new BindingSource();
            _customerBindingSource.DataSource = _viewModel.Customers;
            // Настраиавем привязку данных (Data Binding)
            InitializeDataBinginds();
        }

        private void InitializeDataBinginds()
        {
            // ПРИВЯЗКА ДАННЫХ
            // 1. Привязываем DataGridView к коллекции Customers
            dataGridViewCustomers.DataSource = _customerBindingSource;

            // 2. Привязываем TextBox'ы к свойствам выбранного клиента
            // Привязка к Name
            textBoxName.DataBindings.Add("Text", _customerBindingSource,
                "Name", true,
                DataSourceUpdateMode.OnPropertyChanged);

            // Привязка к ContactName
            textBoxContact.DataBindings.Add("Text", _customerBindingSource,
                "ContactName", true,
                DataSourceUpdateMode.OnPropertyChanged);

            // Привязка к Phone
            textBoxPhone.DataBindings.Add("Text", _customerBindingSource,
                "Phone", true,
                DataSourceUpdateMode.OnPropertyChanged);

            // Привязываем кнопки к командам из ViewModel
            buttonSave.Click += (s, e) => _viewModel.SaveCustomerCommand.Execute(null);
            buttonDelete.Click += (s, e) => _viewModel.DeleteCustomerCommand.Execute(null);
        }

        // Обработчик событий для кнопик "Добавить". (можно добавить двойным нажатием мыши)
        private void buttonAdd_Click(object sender, System.EventArgs e)
        {
            // Инициализурем нового Customer
            var newCustomer = new Models.Customer { Id = _viewModel.Customers.Count + 1 };
            
            // Добавляем Customer в Customers (List<Customers>)
            _viewModel.Customers.Add(newCustomer);
            _viewModel.SelectedCustomer = newCustomer;

            _customerBindingSource.MoveLast();
        }
    }
}
