using System;
using System.Collections.Generic;
using System.Text;

namespace CourseCSharp_6Hours
{
    class ExempleSwitchCase
    {
        static void Main()
        {
            string j = "Ten";

            switch (j)
            {
                case "Zero":
                    Console.WriteLine("The value is Zero");
                    break;
                case "One":
                    Console.WriteLine("The value is One");
                    break;
                case "Two":
                    Console.WriteLine("The value is Two");
                    break;
                case "Three":
                    Console.WriteLine("The value is Three");
                    break;
                default:
                    Console.WriteLine("Default");
                    break;
            }
        }
    }
}