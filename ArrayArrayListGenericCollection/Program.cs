using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;

class Program
{
    static void Main(string[] args)
    {
        //arras are strongly typed collections of fixed size. and array list any type
        //arrays are fixed, arraylist are dynamic
        //arrays are better for performance, arraylist are slower
        int[] arrint = new int[5];
        arrint[0] = 1; // Zero index
        arrint[1] = 2;

        string [] arrstr = new string[5];
        arrstr[0] = "Hasan";
        //Array is strongly typed. You cannot add different data type value in an array.

        ArrayList arraylist = new ArrayList();
        arraylist.Add(10); //int
        arraylist.Add("Hello"); //string

        List<int> listint = new List<int>();    // define the data type during declaration
        listint.Add(100);

        List<string> liststr = new List<string>();
        liststr.Add("World");
        listint.Add(200);

        /************************** for/foreach loop **************************/
        for (int i = 0; i < arrint.Length; i++)
        {
            if (i > 0)
            {
                Console.WriteLine(i);
            }
            else
            {
                Console.WriteLine("Index 0");
            }
        }
        foreach (int temp in arrint)
        {            
                Console.WriteLine(temp);         
        }
    }
}