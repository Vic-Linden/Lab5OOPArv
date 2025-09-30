using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5OOPArv
{
    internal class Elephant : Animal
    {
        public double TrunkLength { get; set; }

        //konstruktor
        public Elephant(string breed, string name, int age, string colour, string house, double trunkLength)
            : base(breed, name, age, colour, house)
        {
            TrunkLength = trunkLength;
        }

        //Default-Konstruktor
        public Elephant() : base("Elephant", "The big grey", 8, "Grey", "Zavannah")
        {
            TrunkLength = 100.50; //standardvärdet.
        }
        public void SprayWater()
        {
            Console.WriteLine($"{Name} spray's water everywhere!");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} trumpets loudly!");
        }


    }
}
