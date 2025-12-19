using System;

namespace PolymorphismAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // using polymorphism:
            IQuittable employee = new Employee();

            // calling the Quit method through the interface
            employee.Quit();

            Console.ReadLine();
        }
    }
}
