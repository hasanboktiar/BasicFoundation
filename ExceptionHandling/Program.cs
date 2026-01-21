using System;

namespace ExceptionHandling
{
	class Program
	{
		static void Main(string[] args) 
		{
			//int i = "Hasan";    // This will cause a compile-time error in C# 14.0
			int i = 10; // Correct assignment
			Console.WriteLine(i);

			int num1 = 0;
            int num2 = 0;
			Console.WriteLine("Enter num1:");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter num2:");
            num2 = Convert.ToInt32(Console.ReadLine());
			try
			{
                int output = num1 / num2;
                Console.WriteLine("The division is: " + output);
            }
			catch (Exception ex)
			{
                Console.WriteLine("Error has happend: " + ex.Message);
                throw;
			}
			

        }
	}
}