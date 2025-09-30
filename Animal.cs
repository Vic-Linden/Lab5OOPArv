using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5OOPArv
{
    internal class Animal

    {

        public string Breed { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Colour { get; set; }
        public string House { get; set; }

        //Konstuktorn med defaultvärden.
        public Animal(string breed, string name, int age, string colour, string house)
        {
            Breed = breed;
            Name = name;
            Age = age;
            Colour = colour;
            House = house;
        }
        
        
        public void Eat()
        {
            Console.WriteLine($"{Name} is eating.");
        }

        public void Sleep()
        {
            Console.WriteLine($"{Name} is sleeping.");
        }


        public virtual void MakeSound() //Kan ändras i subklasserna.
        {
            Console.WriteLine($"{Name} makes a sound.");
        }



    }
}
