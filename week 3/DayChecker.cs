using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_3
{
    using System;

    public class DayChecker
    {
        public void CheckDayOfWeek()
        {
            Console.Write("Enter a number (1–7): ");
            int dayNumber = Convert.ToInt32(Console.ReadLine());

            // Using if-else
            Console.WriteLine("\nUsing if-else:");
            if (dayNumber == 1)
                Console.WriteLine("Sunday");
            else if (dayNumber == 2)
                Console.WriteLine("Monday");
            else if (dayNumber == 3)
                Console.WriteLine("Tuesday");
            else if (dayNumber == 4)
                Console.WriteLine("Wednesday");
            else if (dayNumber == 5)
                Console.WriteLine("Thursday");
            else if (dayNumber == 6)
                Console.WriteLine("Friday");
            else if (dayNumber == 7)
                Console.WriteLine("Saturday");
            else
                Console.WriteLine("Invalid day number");

            // Using switch
            Console.WriteLine("\nUsing switch:");
            switch (dayNumber)
            {
                case 1:
                    Console.WriteLine("Sunday");
                    break;
                case 2:
                    Console.WriteLine("Monday");
                    break;
                case 3:
                    Console.WriteLine("Tuesday");
                    break;
                case 4:
                    Console.WriteLine("Wednesday");
                    break;
                case 5:
                    Console.WriteLine("Thursday");
                    break;
                case 6:
                    Console.WriteLine("Friday");
                    break;
                case 7:
                    Console.WriteLine("Saturday");
                    break;
                default:
                    Console.WriteLine("Invalid day number");
                    break;
            }
        }
    }

}
