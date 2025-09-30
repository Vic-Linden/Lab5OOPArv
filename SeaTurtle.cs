using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5OOPArv
{
    internal class SeaTurtle : Animal
    {
        public double ShellSize { get; set; }

        //konstruktor
        public SeaTurtle(string breed, string name, int age, string colour, string house, double shellSize)
            : base(breed, name, age, colour, house)
        {
            ShellSize = shellSize;
        }

        //default-konstruktor
        public SeaTurtle() : base("Sea Turtle", "Hank", 15, "Green", "Aquarium")
        {
            ShellSize = 30.50; //Standardvärdet
        }

        public void Swim()
        {
            Console.WriteLine($"{Name} is swimming relaxed.");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} goes blub-blub!");
        }
    }
}
