using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5OOPArv
{
    internal class Monkey : Animal
    {
        public bool HasTail { get; set; }

        //Konstruktor
        public Monkey(string breed, string name, int age, string colour, string house, bool hasTail)
            : base(breed, name, age, colour, house)
        {        
            HasTail = hasTail; 
        }

        //Defult-konstruktor
        public Monkey() : base("Monkey", "Kong", 5, "Brown", "Jungle")
        {
            HasTail = true; //Standardvärdet
        }
        public void ClimbTree()
        {
            Console.WriteLine($"{Name} likes to climb trees!");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} goes Oh-oh-Ah-ah!");
        }
    }
}
