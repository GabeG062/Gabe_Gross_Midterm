using System;

using ProfessorClasses;

namespace ProfessorTests
{
    class Program
    {
        static void Main(string[] args)
        {
            TestProfessorConstructors();
        }
        
            static void TestProfessorConstructors()
        {
            Professor p1 = new Professor();
            Professor p2 = new Professor(12345678, "Thomas", "Thurn", "CS");

            Console.WriteLine("Testing both constructors");
            Console.WriteLine("Default constructor.  Expecting default values. " + p1.ToString());
            Console.WriteLine("Overloaded constructor.  Expecting 12345678,CS, Thomas, Thurn " + p2.ToString());
            Console.WriteLine();
        }

        static void TestProfessorToString()
        {
            Professor p1 = new Professor(12345678, "Thomas", "Thurn", "CS");

            Console.WriteLine("Testing ToString");
            Console.WriteLine("Expecting 12345678,CS, Thomas, Thurn " + p1.ToString());
            Console.WriteLine("Expecting 12345678,CS, Thomas, Thurn " + p1);
            Console.WriteLine();
        }

        static void TestProfessorPropertyGetters()
        {
            Professor p1 = new Professor(12345678, "Thomas", "Thurn", "CS");

            Console.WriteLine("Testing getters");
            Console.WriteLine("Lnumber.  Expecting 12345678 " + p1.Lnumber);
            Console.WriteLine("Department.  Expecting CS " + p1.Department);
            Console.WriteLine("firstName.  Expecting First. " + p1.FirstName);
            Console.WriteLine("lastName.  Expecting Name. " + p1.LastName);
            Console.WriteLine();
        }

        static void TestProfessorPropertySetters()
        {
            Professor p1 = new Professor(12345678, "Thomas", "Thurn", "CS");

            Console.WriteLine("Testing setters");
            p1.Lnumber = 12345678;
            p1.Department = "CS";
            p1.FirstName = "Second";
            p1.LastName = "Third";
            Console.WriteLine("Expecting linked@email.com, Second, 1265, Third, 321-654-0987 " + p1);
            Console.WriteLine();
        }
    }
}
