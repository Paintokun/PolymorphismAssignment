using System;

namespace PolymorphismAssignment
{
    // implements iquittable
    class Employee : Person, IQuittable
    {
        // implementing SayName from Person
        public override void SayName()
        {
            Console.WriteLine("Name: " + FirstName + " " + LastName);
        }

        // implementing Quit from IQuittable
        public void Quit()
        {
            Console.WriteLine("Employee has quit the job.");
        }
    }
}
