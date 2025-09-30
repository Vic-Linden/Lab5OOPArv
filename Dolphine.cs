using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5OOPArv
{
    internal class Dolphine : SeaTurtle
    {
        public int JumpHeight { get; set; }

        //Konstruktorn för att skapa egen delfin
        public Dolphine(string breed, string name, int age, string colour, string house, double ShellSize, int jumpHeight)
            : base(breed, name, age, colour, house, ShellSize)
        {
            JumpHeight = jumpHeight; //använder värdet som ska skickas in.
        }

        //default-konstruktorn för en standard delfin.
        public Dolphine() : base("Dolphine", "Willy", 10, "Blue", "Aquarium", 5.0 )
        {
            JumpHeight = 5; //standardvärde
        }
        public void DoTrick()
        {
            Console.WriteLine($"{Name} jumps {JumpHeight} meter in the air!");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} does a click-click sound!");
        }
        
    }
}
