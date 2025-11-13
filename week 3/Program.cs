namespace week_3
{

    using System;

    class Program
    {
        static void Main(string[] args)
        {

            // Task 1:
            Operators op = new Operators();

            // Calling methods
            op.Add(10, 5);
            op.Subtract(10, 5);
            op.Multiply(10, 5);
            op.Divide(10, 5);
            op.OddEvenFinder(7);


            //Task 2: 
            NullOperations nullOps = new NullOperations();
            nullOps.PerformNullChecks();


            //Task 3:
            AgeChecker ageChecker = new AgeChecker();
            ageChecker.CheckAgeCategory();


            //Task 4:
            DayChecker dayChecker = new DayChecker();
            dayChecker.CheckDayOfWeek();


            //Task 5:
            LoopTasks loopTasks = new LoopTasks();

            Console.WriteLine("=== Task 5: Loops ===\n");

            // Part 1: For loop
            loopTasks.SumUsingForLoop();

            // Part 2: While loop
            loopTasks.PrintUsingWhileLoop();

            // Part 3: Foreach loop
            loopTasks.SumUsingForEachLoop();



            //Task 6: 
            ExceptionTasks exceptionTasks = new ExceptionTasks();

            Console.WriteLine("=== Task 6: Try Catch Finally ===\n");

            // Task 1: Handle invalid number format
            exceptionTasks.NumberInputTask();

            // Task 2: Handle password length exception
            exceptionTasks.PasswordCheckTask();
        }
    }


}
