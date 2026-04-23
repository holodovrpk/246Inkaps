using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _246Inkaps
{
    internal class User
    {
        public string Name { get; set; }
        public string Email { get; private set; }
        private int age;
        public int Age { 
            get { return age; }
            set { 
                if (value > 0)
                    age = value;
            } 
        }
        public int FollowersCount { get; private set; }
        public string Status { get; set;}


        public User(string Name, string Email, int Age, int FollowersCount, string Status)
        {
            this.Name = Name;
            this.Email = Email;
            this.Age = Age;
            this.FollowersCount = FollowersCount;
            this.Status = Status;
        }



        public string AddFollowers(int count)
        {
            if (count > 0 && count < 500)
            {
                FollowersCount += count;
                return $"Кол-во подписчиков увеличено на {count}";
            }
            return $"Кол-во подписчиков не увеличено (некор/накрутка)";
        }

        public string SetEmail(string email_user)
        {
            int ind_at = email_user.IndexOf("@");
            int ind_point = email_user.IndexOf(".");

            if (ind_at > 0 && ind_point > ind_at+2)
            {
                Email = email_user;
                return $"Email успешно обновлен";
            }
            return $"Email не обновлен";
        }


        public string Show()
        {
            return $"Имя: {Name}, Почта: {Email}, Годики: {Age}, Подписота: {FollowersCount}, Статус: {Status}";
        }

    }
}
