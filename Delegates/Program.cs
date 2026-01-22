using System;

namespace Delegates
{
	class Program
	{
		static void Main(string[] args)
		{
			MyClass x = new MyClass();
			x.streamObj = IamListening; // assign the method IamListening to the delegate streamObj
            Task t = new Task(x.Task);
			t.Start(); // Start the task from MyClass stream 1,2,3,4,5 this is delegate example
                       // streaming object is a deligate 
                       // main is a listener and MyClass is streaming data by using streaming object
                       // streaming object is a deligate
        }
        static void IamListening(int i)
		{
			Console.WriteLine(i); ;
        }
    }
	class MyClass
	{
		public delegate void Stream(int i); // declare a delegate 
		public Stream streamObj; // create an instance of the delegate
        public void Task()
		{
			for (int i = 0; i < 100000; i++)
			{
				Thread.Sleep(1000);
				streamObj(i); // invoke the delegate to call the method assigned to it
            }
		}
    }
}