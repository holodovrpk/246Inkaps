using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _246Inkaps
{
    // Класс User описывает пользователя
    internal class User
    {
        // Открытое свойство для имени пользователя
        public string Name { get; set; }

        // Свойство Email можно читать снаружи, но изменять только внутри класса
        public string Email { get; private set; }

        // Приватное поле для хранения возраста
        private int age;

        // Свойство Age с проверкой:
        // возраст должен быть больше 0
        public int Age
        {
            get { return age; }
            set
            {
                if (value > 0)
                    age = value;
            }
        }

        // Количество подписчиков можно читать снаружи,
        // но изменять только внутри класса
        public int FollowersCount { get; private set; }

        // Статус пользователя (можно менять свободно)
        public string Status { get; set; }

        // Конструктор класса:
        // создаёт объект User и задаёт начальные значения
        public User(string Name, string Email, int Age, int FollowersCount, string Status)
        {
            this.Name = Name;
            this.Email = Email;
            this.Age = Age;
            this.FollowersCount = FollowersCount;
            this.Status = Status;
        }

        // Метод для добавления подписчиков
        // Увеличивает число подписчиков, если count > 0 и < 500
        public string AddFollowers(int count)
        {
            if (count > 0 && count < 500)
            {
                FollowersCount += count;
                return $"Кол-во подписчиков увеличено на {count}";
            }

            // Если число некорректное или похоже на накрутку
            return $"Кол-во подписчиков не увеличено (некор/накрутка)";
        }

        // Метод для изменения email
        // Проверяет, что в строке есть символ '@' и точка после него
        public string SetEmail(string email_user)
        {
            int ind_at = email_user.IndexOf("@");     // индекс символа '@'
            int ind_point = email_user.IndexOf(".");  // индекс точки '.'

            // Проверка:
            // '@' не должен быть первым символом
            // точка должна быть после '@' минимум через 2 символа
            if (ind_at > 0 && ind_point > ind_at + 2)
            {
                Email = email_user;
                return $"Email успешно обновлен";
            }

            // Если email некорректный
            return $"Email не обновлен";
        }

        // Метод Show возвращает строку со всей информацией о пользователе
        public string Show()
        {
            return $"Имя: {Name}, Почта: {Email}, Годики: {Age}, Подписота: {FollowersCount}, Статус: {Status}";
        }
    }
}