using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5OOPArv
{
    internal class Zoo
    {
        private List<Animal> animals = new List<Animal>(); //en samlad lista med min klass-Animal.
        private int capacity = 5;

        public void addAnimal(Animal animal)
        {
            if (animals.Count < capacity)
            {
                animals.Add(animal);
                Console.WriteLine($"{animal.Name} the {animal.Breed}, is added to the zoo!");
            }
            else
            {
                Console.WriteLine("Sorry, The zoo is full now.");
            }
        }
    }
}
