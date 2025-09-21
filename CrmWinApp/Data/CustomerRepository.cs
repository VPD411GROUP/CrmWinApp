using CrmWinApp.Models;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace CrmWinApp.Data
{
    // Класс, выполняющий все манипуляции с БД
    public class CustomerRepository
    {
        // Поле для подключения к БД
        private readonly string _connectionString;

        // Конструктор
        public CustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
            InitializeDatabase();
        }

        // Инициализация БД
        private void InitializeDatabase()
        {
            // Инициализурем connection
            using (var connection = new SqliteConnection(_connectionString))
            {
                // Открываем соединение
                connection.Open();
                var command = connection.CreateCommand();

                // Создаем таблицу
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Customers (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        ContactName TEXT,
                        Phone TEXT
                    )";

                // Выходим
                command.ExecuteNonQuery();
            }
        }

        // Метод для получения всех Customer
        public List<Customer> GetAll()
        {
            // Инициализируем новый List<Customer>
            var customers = new List<Customer>();
            
            // Открываем новое соединение
            using (var connecton = new SqliteConnection(_connectionString))
            {
                connecton.Open();
                var command = connecton.CreateCommand(); // Создаем команду
                command.CommandText = "SELECT * FROM Customers";
                /*command.CommandText = @"
                    SELECT Id, Name, ContactName, Phone
                    FROM Customers
                    WHERE Name LIKE @searchTerm OR ContactName LIKE @searchTerm";*/ // Выбираем всех из Customers

                // Используем reader (для стриминга)
                using (var reader = command.ExecuteReader())
                {
                    // Пока идет чтение
                    while (reader.Read())
                    {
                        // Добавляем объекты в Customers
                        customers.Add(new Customer
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Name = reader.GetString(reader.GetOrdinal("Name")),
                            ContactName = reader.IsDBNull(reader.GetOrdinal("ContactName")) ?
                                          null : reader.GetString(reader.GetOrdinal("ContactName")),
                            Phone = reader.GetString(reader.GetOrdinal("Phone"))
                        });
                    }
                }
            }
            // Возвращаем List<Customer>
            return customers;
        }

        // Метод для добавления экземпляра
        public void Add (Customer customer)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();

                // Добавляем (INSERT) запросом Customer'а в Customers
                command.CommandText =
                    "INSERT INTO Customers (Name, ContactName, Phone) VALUES (@name, @contact, @phone)";

                // Присваиваем параметры
                command.Parameters.AddWithValue("@name", customer.Name);
                command.Parameters.AddWithValue("@contact", customer.ContactName);
                command.Parameters.AddWithValue("@phone", customer.Phone);

                // Выходим
                command.ExecuteNonQuery();
            }
        }

        // Метод для обновления экземпляра
        public void Update(Customer customer)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    UPDATE Customers
                    SET Name = @name, ContactName = @contact, Phone = @phone
                    WHERE Id = @id";

                command.Parameters.AddWithValue("@name", customer.Name);
                command.Parameters.AddWithValue("@contact", customer.ContactName);
                command.Parameters.AddWithValue("@phone", customer.Phone);
                command.Parameters.AddWithValue("@id", customer.Id);

            }
        }

        // Метод для удаления экземпляра
        public void Delete(int id)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                
                // Запрос, удаляющий по ID
                command.CommandText = "DELETE FROM Customers WHERE Id = @id";
                command.Parameters.AddWithValue("@id", id);

                // Выходим
                command.ExecuteNonQuery();
            }
        }
    }
}
