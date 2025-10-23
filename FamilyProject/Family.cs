using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FamilyProject
{
    public class Family
    {
        private List<Person> members;
        private string familyName;
        private int memberCount;
        public List<Person> Members { get; set; }
        public string FamilyName { get; set; }
        public int MemberCount
        {
            get
            {
                return Members.Count;
            }
        }
        public Family()
        {
            Members = new List<Person>();
        }
        public Person GetOldestMember()
        {
            if (Members.Count == 0)
            {
                return null;
            }
            return Members.OrderByDescending(m => m.Age).First();
        }
        public void PrintFamilyDetails()
        {
            Console.WriteLine($"Family Name: {FamilyName}");
            Console.WriteLine($"Member Count: {MemberCount}");
            Console.WriteLine("Members:");
            foreach (Person member in Members)
            {
                member.PrintPersonDetails();
            }
        }
    }
}
