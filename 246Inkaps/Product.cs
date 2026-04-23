using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _246Inkaps
{
    internal class Product
    {
        
        public string Name {get; set;}

        private double price;

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public void Show()
        {
            Console.WriteLine($"{Name}, цена: {Price}");
        }

    }
}

