using System;
using System.Threading;

namespace ThreadAndMultiThreadSafetyPooling
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Start Parallel Execution!");
            /*-------------Parallel Execution using Threads-----------------*/
            Thread thread1 = new Thread(new ThreadStart(Fun1));
            Thread thread2 = new Thread(new ThreadStart(Fun2));

            thread1.Start(); // Start execution of Fun1 parallelly
            thread2.Start(); // Start execution of Fun2 parallelly

            Console.WriteLine("One by One Execution!");
            /*--------------One by One Execution-------------------*/
            Fun1(); // Fun1() run first
            Fun2();// Fun2() run second


            Console.WriteLine("TPL Execution!");
            /*------------------------TPL Task Parallel Library---------------------*/
            Task t1 = new Task(Fun1); // don not thread affinity
            Task t2 = new Task(Fun2);
            t1.Start();
            t2.Start();
            
            Console.WriteLine("End!"); // Main thread work

            /*-------------- async and await-------------------*/
            Fun11(); // synchronous call to Fun11; .Net runtime handles the context switching and autometically creates threads
            Fun22(); // synchronous call to Fun22; thread affinity is not guaranteed thread pool threads will be used 
        }

        static void Fun1()
        {
            for (int i = 0; i < 10; i++)
            {
                Thread.Sleep(1000);
                Console.WriteLine("Fun1: " + i);
            }
        }
        static void Fun2()
        {
            for (int i = 0; i < 10; i++)
            {
                Thread.Sleep(1000);
                Console.WriteLine("Fun2: " + i);
            }
        }
        static async void Fun11() // async method 
        {
            for (int i = 0; i < 10; i++)
            {
                await Task.Delay(1000); // await and Thread.Sleep are different; await means do not block the thread; await works with async
                Console.WriteLine("Fun11: " + i);
            }
        }
        static async void Fun22()
        {
            for (int i = 0; i < 10; i++)
            {
                await Task.Delay(1000);
                Console.WriteLine("Fun22: " + i);
            }
        }
        /*--------------Thread Safety Pooling-------------------*/
        int num1 = 10;
        int num2 = 10;
        async void DivideNumbers()
        {
            int div = num1 / num2; // thread 2
            num2 = 0; // thread 1
        }
        
    }
}