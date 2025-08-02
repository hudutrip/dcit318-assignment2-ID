
using System;

namespace InterfaceShowcase
{
    // Interface
    interface IDrivable
    {
        void Drive();
    }
    // Class implementing IDrivable
    class Truck : IDrivable
    {
        public void Drive()
        {
            Console.WriteLine("Truck rumbles down the road");
        }
    }

    // Class implementing IDrivable
    class Scooter : IDrivable
    {
        public void Drive()
        {
            Console.WriteLine("Scooter zips through traffic");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IDrivable truck = new Truck();
            IDrivable scooter = new Scooter();

            Console.WriteLine("On the Move:");
            truck.Drive();
            scooter.Drive();
        }
    }
}