using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5OOPArv
{
    internal class Shark : SeaTurtle
    {
        public bool IsAggressive { get; set; }

        //konstruktor 
        public Shark(string breed, string name, int age, string colour, string house, double ShellSize)
            : base(breed, name, age, colour, house, ShellSize)
        {
            IsAggressive = true; //standardvärde för varje skapad haj.
        }

        //default-konstruktor
        public Shark() : base("Shark", "Jaws", 13, "Grey", "Aquarium", 0.0)
        {
            IsAggressive = true; 
        }
        public void SmellBlood()
        {
            Console.WriteLine($"{Name} smells blood and gets excited.");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} goes Dun-DUn-DUN-DUN-DUN!");
        }
    }
}
