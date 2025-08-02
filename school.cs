using System;

namespace InheritanceShowcase
{
    // Base class
    class Creature
    {
        public virtual void Speak()
        {
            Console.WriteLine("A primal noise echoes");
        }
    }

    // Derived class Wolf
    class Wolf : Creature
    {
        public override void Speak()
        {
            Console.WriteLine("Howl!");
        }
    }

    // Derived class Tiger
    class Tiger : Creature
    {
        public override void Speak()
        {
            Console.WriteLine("Roar!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Creature baseCreature = new Creature();
            Wolf wolf = new Wolf();
            Tiger tiger = new Tiger();

            Console.WriteLine("Wild Calls:");
            baseCreature.Speak();
            wolf.Speak();
            tiger.Speak();
        }
    }
}