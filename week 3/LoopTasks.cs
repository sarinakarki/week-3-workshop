using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_3
{
    using System;

    public class LoopTasks
    {
        //  Task 1: Sum from 1 to N using for loop 
        public void SumUsingForLoop()
        {
            Console.Write("Enter a number (N): ");
            int N = Convert.ToInt32(Console.ReadLine());

            int sum = 0;
            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }

            Console.WriteLine($"The sum from 1 to {N} is: {sum}");
        }

        //  Task 2: Print 1 to 20 using while loop 
        public void PrintUsingWhileLoop()
        {
            Console.WriteLine("\nNumbers from 1 to 20 (skip multiples of 4, stop at 15):");
            int i = 1;

            while (i <= 20)
            {
                if (i % 4 == 0)
                {
                    i++;
                    continue; // skip multiples of 4
                }

                if (i == 15)
                {
                    Console.WriteLine("Stopped at 15");
                    break; // stop when number is 15
                }

                Console.WriteLine(i);
                i++;
            }
        }

        //  Task 3: Sum of array elements using foreach loop 
        public void SumUsingForEachLoop()
        {
            int[] numbers = { 2, 5, 8, 3, 7 }; // sample array
            int sum = 0;

            Console.WriteLine("\nArray elements:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
                sum += num;
            }

            Console.WriteLine($"\nSum of array elements: {sum}");
        }
    }

}
