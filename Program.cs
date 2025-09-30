namespace Lab5OOPArv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
        
            Monkey monkey = new Monkey("Monkey", "Kong", 5, "Brown", "Jungle", true);
            monkey.MakeSound();

            Elephant elephant = new Elephant("Elephant","The big grey", 8, "Grey", "Zavannah", 100.50);
            elephant.MakeSound();

            SeaTurtle seaTurtle = new SeaTurtle("Sea Turtle", "Hank", 15, "Green", "Aquarium", 30.50);
            seaTurtle.MakeSound();

            Dolphine dolphine = new Dolphine("Dolphine", "Willy", 10, "Blue", "Aquarium", 0.0, 5);
            dolphine.MakeSound();

            Shark shark = new Shark("Shark", "Jaws", 13, "Grey", "Aquarium", 0.0);
            shark.MakeSound();




            
            //om jag vill skriva ut i konsolen att djuren har lags till på Zoo'et. 
            Zoo zoo = new Zoo();
            //zoo.addAnimal(monkey);
            //zoo.addAnimal(elephant);
            //zoo.addAnimal(seaTurtle);
            //zoo.addAnimal(dolphine);
            //zoo.addAnimal(shark);




        }
    }
}
