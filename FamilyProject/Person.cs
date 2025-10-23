using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FamilyProject
{
    public class Person
    {
        // print person details method
        private string name;
        private int age;
        private string relation;

        public string Name { get; set; }
        public int Age { get; set; }
        public string Relation { get; set; }
        public void PrintPersonDetails()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Relation: {Relation}");
        }
        public Person() { }
        public Person(string name, int age, string relation)
        {
            Name = name;
            Age = age;
            Relation = relation;
        }

    }
}
