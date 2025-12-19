using System;

namespace PolymorphismAssignment
{
    abstract class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // abstract method
        public abstract void SayName();
    }
}
