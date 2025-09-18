using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace л_дз1
{
    internal class Tovar
    {
        public int Price { get; set; }
        public string Name { get; set; }

        public Tovar(string name, int price)
        {
            this.Name = name;
            this.Price = price;
        }
        public void Display()
        {
            Console.WriteLine("Товар {0}, стоит {1} \n", Name, Price);
        }
    }

    class Bike : Tovar
    {
        public int CountWheel { get; set; }
        public Bike (string name, int price, int countWheel) : base(name, price)
        {
            CountWheel = countWheel;
        }
    }

    class MountBike : Bike
    {
        public int Speed { get; set; }
        
        public MountBike (string name, int price, int speed, int countWheel) : base(name, price, countWheel)
        {
            Speed = speed;
        }
       
    }

    class Scooter : Tovar
    {
        public string electro;
        public bool Electro { get; set; }
        public Scooter(string name, int price, bool Electro) : base(name, price)
        {
            if (!Electro)
                electro = "не электрический, нужно толкать...";
            else
                electro = "электрический, осторожно!";
        }
       
    }
}
