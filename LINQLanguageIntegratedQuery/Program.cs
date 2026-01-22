using System;


namespace LINQLanguageIntegratedQuery
{
	class Program
	{
		static void Main(string[] args)
		{
			List<Customer> customers = new List<Customer>
			{
				new Customer { Id = 1, Name = "Alice", Age = 30 },
				new Customer { Id = 2, Name = "Bob", Age = 25 },
				new Customer { Id = 3, Name = "Charlie", Age = 25 },
				new Customer { Id = 4, Name = "Diana", Age = 28 }
			};

			var query = (from customer in customers
						 where customer.Age == 25
						 select customer);

			foreach (var item in query)
			{
				Console.WriteLine(item.Name);
			}
			Console.ReadLine();
        }

		public class Customer
		{
			public int Id { get; set; }
			public string Name { get; set; }
			public int Age { get; set; }
        }
    }
}