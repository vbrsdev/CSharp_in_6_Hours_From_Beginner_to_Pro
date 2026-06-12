using System;
using System.Collections.Generic;
using System.Text;

namespace CourseCSharp_6Hours
{
    class ExempleDoWhile
    {
        static void Main()
        {
            int x = 10;

            do
            {
                Console.WriteLine("x = " + x);
                x--;
            }while (x > 0);

        }
    }
}
