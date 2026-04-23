namespace _246Inkaps
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<User> users = new List<User>();
            int n = 3;

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Юзер №{i+1}");
                Console.Write("  Имя: ");
                string name = Console.ReadLine();
                Console.Write("  Возраст: ");
                int age = Convert.ToInt32(Console.ReadLine());
                Console.Write("  Email: ");
                string email= Console.ReadLine();
                
                
                User u = new User(name, email, age, 0, "Активен");
                users.Add(u);
            }

            string mes;

            users[0].Age = 100;
            users[1].Age = -100;

            users[0].SetEmail("ffff@ff.ss");
            users[1].SetEmail("vvvv.vvv@fff");

            mes = users[0].AddFollowers(400);
            Console.WriteLine(mes);
            mes = users[1].AddFollowers(1000);
            Console.WriteLine(mes);

            Console.WriteLine("Все юзеры: ");
            foreach (User u in users)
            {
                Console.WriteLine(u.Show());
            }

            Console.Write("Введите возраст для выборки: ");
            int age_us = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Все юзеры старше {age_us}: ");
            foreach (User u in users)
            {
                if (u.Age > age_us)
                Console.WriteLine(u.Show());
            }


        }
    }
}
