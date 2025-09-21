namespace CrmWinApp.Models
{
    // Создаем класс обычного пользователя (покупателя)
    public class Customer
    {
        public int Id { get; set; } // ID для хранения в БД
        public string Name { get; set; } // Название компании
        public string ContactName { get; set; } // Имя контактного лица
        public string Phone {  get; set; } // Телефон

        // Далее можно добавить другие поля
    }
}

