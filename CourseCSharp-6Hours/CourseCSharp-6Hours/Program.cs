using System;
using System.Collections.Generic;
using System.Text;

namespace CourseCSharp_6Hours
{
    class ExempleDoWhile
    {
        static void Main()
        {
            int x = -10;
            int y = -90;

            if (x >= 0 && y >= 0)
            {
                Console.WriteLine("both numbers positive");
            }
            else if (x >= 0 || y >= 0)
            {
                Console.WriteLine("atleast one number is positive");
            }
            else
            {
                Console.WriteLine("both numbers are negative");
            }
        }
    }
}