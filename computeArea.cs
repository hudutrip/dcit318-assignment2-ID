
using System;

namespace AbstractClassShowcase
{
    // Abstract base class
    abstract class Form
    {
        public abstract double ComputeArea();
    }
    // Derived class Disk
    class Disk : Form
    {
        private double radius;

        public Disk(double radius)
        {
            this.radius = radius;
        }
        public override double ComputeArea()
        {
            return Math.PI * radius * radius;
        }
    }

    // Derived class Box
    class Box : Form
    {
        private double length;
        private double width;

        public Box(double length, double width)
        {
            this.length = length;
            this.width = width;
        }
        public override double ComputeArea()
        {
            return length * width;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Disk disk = new Disk(3.0);
            Box box = new Box(5.0, 7.0);

            Console.WriteLine($"Disk Area: {disk.ComputeArea():F2}");
            Console.WriteLine($"Box Area: {box.ComputeArea():F2}");
        }
    }
}