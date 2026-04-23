namespace _246Inkaps
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Создаём список пользователей
            List<User> users = new List<User>();

            // Количество пользователей, которых нужно ввести
            int n = 3;

            // Цикл для ввода данных о пользователях
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Юзер №{i + 1}");

                // Ввод имени
                Console.Write("  Имя: ");
                string name = Console.ReadLine();

                // Ввод возраста
                Console.Write("  Возраст: ");
                int age = Convert.ToInt32(Console.ReadLine());

                // Ввод email
                Console.Write("  Email: ");
                string email = Console.ReadLine();

                // Создаём нового пользователя:
                // подписчиков сначала 0, статус "Активен"
                User u = new User(name, email, age, 0, "Активен");

                // Добавляем пользователя в список
                users.Add(u);
            }

            // Переменная для хранения сообщений от методов
            string mes;

            // Проверка свойства Age:
            // первому пользователю задаём корректный возраст
            users[0].Age = 100;

            // второму пользователю задаём некорректный возраст
            // значение не изменится, т.к. в свойстве есть проверка
            users[1].Age = -100;

            // Проверка метода SetEmail:
            // первому пользователю задаём корректный email
            users[0].SetEmail("ffff@ff.ss");

            // второму пользователю задаём некорректный email
            users[1].SetEmail("vvvv.vvv@fff");

            // Проверка метода AddFollowers:
            // добавляем корректное число подписчиков
            mes = users[0].AddFollowers(400);
            Console.WriteLine(mes);

            // Пытаемся добавить слишком много подписчиков (накрутка)
            mes = users[1].AddFollowers(1000);
            Console.WriteLine(mes);

            // Выводим информацию обо всех пользователях
            Console.WriteLine("Все юзеры: ");
            foreach (User u in users)
            {
                Console.WriteLine(u.Show());
            }

            // Просим пользователя ввести возраст для фильтрации
            Console.Write("Введите возраст для выборки: ");
            int age_us = Convert.ToInt32(Console.ReadLine());

            // Выводим только тех пользователей, чей возраст больше введённого
            Console.WriteLine($"Все юзеры старше {age_us}: ");
            foreach (User u in users)
            {
                if (u.Age > age_us)
                    Console.WriteLine(u.Show());
            }
        }
    }
}