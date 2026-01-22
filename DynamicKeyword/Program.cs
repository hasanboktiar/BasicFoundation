using System;

namespace DynamicKeyword
{
    class Program
    {
        static void Main(string[] args) 
        {
            dynamic cust = new Customer();
            cust.Name = "Contoso Ltd.";
            cust.Age = 42; // This will compile, but will throw a RuntimeBinderException at runtime
        }
    }

    class Customer
    {
        public string Name = "";
    }
}