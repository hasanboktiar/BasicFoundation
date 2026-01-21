using System;
using DLLConcept;
class Program
{
    static void Main(string[] args)
    {   Class1 obj = new Class1();  

        Console.WriteLine("Hello, World!" +
            obj.getCurrentDateTime());
        Console.ReadLine();
    }
}
