using System;

namespace ConstantEnums
{
    class Program
    {
        const double Pi = 3.14159;

        enum CustomError
        {
            FileNotFound = 1001,
            SocketError = 1002,
            Unknown = 1003            
        }
        
        static void Main(string[] args)
        {
            /*--------------Single constant--------------*/
            double d = Convert.ToDouble(Console.ReadLine());
            if (d == Pi)
            {
                Console.WriteLine("this is value of Pi");
            }
            /*--------------Group of constants as enum--------------*/
            CustomError error = (CustomError)1001;
            if (error == CustomError.FileNotFound)
            {
                // file not found error
            }
            else if (error == CustomError.SocketError)
            {
                //  socket exception
            }
            else if (error == CustomError.Unknown)
            {
                //  Unknown exception
            }
        }
    }
}