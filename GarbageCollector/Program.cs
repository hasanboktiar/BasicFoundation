using System;
using System.Collections.Generic;

namespace GarbageCollector
{
	class Program
	{
		static void Main(string[] args)
		{
            /****************Automatically Garbage Collection Example****************/
            int i = 10; // Value type stored in stack
            Customer customer = new Customer(); // Reference type stored in heap
			object y = 10; // Boxed value type stored in heap

            /****************Manual Garbage Collection Example****************/
            List<Customer> customers = new List<Customer>();
			
			for (int j = 0; j < 100000; j++)
			{
				customers.Add(new Customer { Id = j, Name = "Customer " + j, Age = 20 + (j % 30) });
			}
			Console.WriteLine("Customers created. Press any key to force garbage collection.");
			Console.ReadKey();
			// Force garbage collection
			GC.Collect();
			GC.WaitForPendingFinalizers();
			GC.Collect();
			Console.WriteLine("Garbage collection completed. Press any key to exit.");
			Console.ReadKey();
        }
    }

	class Customer
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public int Age { get; set; }
    }	
}