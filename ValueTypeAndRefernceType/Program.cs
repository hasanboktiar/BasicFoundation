using System;
using System.Diagnostics.Contracts;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

class Program
{
    public struct coordinate
    {
        public int x;
        public int y;
        public int z;

        public void Moveby10()
        {
            x = x+ 10;
            y = y+ 10;
        }
    }
    static void Main(string[] args)
    {
        coordinate xyz = new coordinate();  // value semantic and class are reference semantic
        xyz.x = 10;
        xyz.y = 20; 
        xyz.z = 30;

        coordinate x1y1z1 = xyz; // Copying value of 'xyz' to 'x1y1z1' fresh memory address for x1y1z1 and copying value of xyz
        x1y1z1.x = 100; // Changing value of 'x1y1z1'

        // Value Type
        int a = 10; // Primitive data type
        int b = a; // Copying value of 'a' to 'b' fresh memory address for b and copying value of a
        b = 20; // Changing value of 'b'
        bool o = true; // Primitive data type

        Console.WriteLine("Value Type:");
        Console.WriteLine("a: " + a); // Output: 10
        Console.WriteLine("b: " + b); // Output: 20
        
        // Reference Type
        int[] arr1 = { 1, 2, 3 };
        int[] arr2 = arr1; // Copying reference of 'arr1' to 'arr2'
        arr2[0] = 10; // Changing value in 'arr2'
        
        Console.WriteLine("\nReference Type:");
        Console.WriteLine("arr1[0]: " + arr1[0]); // Output: 10
        Console.WriteLine("arr2[0]: " + arr2[0]); // Output: 10
                
        MyClass obj1 = new MyClass(); // non primitive custom data type
        obj1.var1 = "Hello";
        
        MyClass obj2 = new MyClass();
        obj2 = obj1; // Copying reference of 'obj1' to 'obj2'
        obj2.var1 = "World"; // Changing value in 'obj2'
        Console.WriteLine("\nCustom Reference Type:");
    }

    public static IntPtr Get(object obj)
    {
        if (obj == null)
            return IntPtr.Zero;

        // Returns a stable identity hash for the object's lifetime
        return (IntPtr)System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
    }
}
class MyClass
{
    public string var1 = "";
    public int var2 = 0;
    public Double var3 = 0.0;
    public string var4 = "";
}   