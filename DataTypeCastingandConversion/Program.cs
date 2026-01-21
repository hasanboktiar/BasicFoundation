using System;
class Program
{
    static void Main(string[] args)
    {
        int Counter = 0; // different variable 

        int i = 10; // numeric value without decimal
        object o = i; // boxing
        double d = 20.5; //decimal 
        o=d; // boxing
        string str = "hasan-40"; // any kind of text, numbers with special character
        bool b = true; // true or false
        // casting and conversion
        d = i; // implicit conversion from int to double
        i= (int)d; // explicit conversion from double to int
        i = Convert.ToInt32(str); // conversion from string to int 
        Console.WriteLine("The value of d after implicit conversion from int to double: " + d);        
    }
}
