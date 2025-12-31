using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace playinround
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Random rand = new Random();
            int Roll = 0;

            while (Roll != 5)
            {
                Console.WriteLine("PRESS ENTER TO TRY");
                Console.ReadLine();

                Roll = rand.Next(1, 10);
                Console.WriteLine("ROLLED: " + Roll);
            }

            if (Roll != 5)
                            {
                Console.WriteLine("DOOR CLOSED, TRY AGAIN");
            }

            if (Roll == 5)
            {
                Console.WriteLine("DOOR OPENED, PRESS ENTER TO CONTINUE.");
            }

           Console.ReadLine();
            Console.Clear();



        }
    }
}
