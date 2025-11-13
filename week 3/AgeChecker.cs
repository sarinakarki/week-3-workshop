using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_3
{
    using System;

    public class AgeChecker
    {
        public void CheckAgeCategory()
        {
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            // Using if - else if - else
            if (age < 13)
            {
                Console.WriteLine("You are a Child.");
            }
            else if (age >= 13 && age <= 19)
            {
                Console.WriteLine("You are a Teenager.");
            }
            else
            {
                Console.WriteLine("You are an Adult.");
            }

            // Using switch expression
            string category = age switch
            {
                < 13 => "Child",
                >= 13 and <= 19 => "Teenager",
                _ => "Adult"
            };

            Console.WriteLine("Category (using switch): " + category);
        }
    }

}
