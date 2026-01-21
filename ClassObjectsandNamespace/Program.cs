using System;
using Science;
namespace ClassObjectsandNamespace
{
    class Program
    {
        static void Main(string[] args)
        {
            Maths math = new Maths(); // New and create a object
            int address = math.Add(5, 10); // Call Add method
            Console.WriteLine(address);

            object o = math;

            Maths math1 = new Maths(); // New and create a instance (object)
            int substract = math1.Sub(10, 5); // Call Sub method
            Console.WriteLine(substract);
        }
    } 
}

    namespace Science
    {
        class Maths
        {
            public string About = "This is made by Hasan Boktiar";
            void WhatIsThis()
            {
                Console.WriteLine("This is a simple calculation with does Add and Sub");
            }
            public int Add(int a, int b)
            {
                return a + b;
            }
            public int Sub(int a, int b)
            {
                return a - b;
            }
        }
        class AdvMaths
        {
            public string About = "This is made by Hasan Boktiar";
            void WhatIsThis()
            {
                Console.WriteLine("This is a simple calculation with does Add and Sub");
            }
            public int Add(int a, int b)
            {
                return a * b;
            }
            public int Sub(int a, int b)
            {
                return a / b;
            }
        }
        class Biology
        {
            public string About = "This is made by Hasan Boktiar";
            void WhatIsThis()
            {
                Console.WriteLine("This is a simple calculation with does Add and Sub");
            }
            // Animal age category determination
            public string Animal(string category, int age)
            {
                if (string.IsNullOrEmpty(category))
                {
                    return "Animal category not provided";
                }

                if (age <= 0)
                {
                    return "Invalid age";
                }

                if (age < 2)
                {
                    return category + " is Young";
                }
                else if (age <= 7)
                {
                    return category + " is Adult";
                }
                else
                {
                    return category + " is Old";
                }
            }

            // Human age difference calculation
            public int Human(int personOneAge, int personTwoAge)
            {
                if (personOneAge < 0 || personTwoAge < 0)
                {
                    return 0;
                }

                return Math.Abs(personOneAge - personTwoAge);
            }
        }
    }
