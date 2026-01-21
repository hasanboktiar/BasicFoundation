using System;

class Program
{
    static void Main(string[] args)
    {
        int i = 42; // Primitive data type
        int y   = i;        
        object o = y; // Boxing
        int j = (int)o; // Unboxing
        int j = (int)o; // Unboxing
    }
}