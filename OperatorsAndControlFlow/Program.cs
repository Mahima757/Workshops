using System.Runtime.InteropServices;

namespace OperatorsAndControlFlow
{
    class Program
    {
        static void Main()
        {
            // Add Task 1 to Task 6 here, in this order.
            // ---- Task 1 ----
            int points = 10;                 // TODO 1: start with 10 points
            // TODO 2: add 5 using +=, then double using *=
            points += 5;
            points *= 2;
            Console.WriteLine($"Final points:{points}");
            // TODO 3: compare final points with 25 using >= and print the bool
            bool higher = points >= 25;
            Console.WriteLine($"At least 25 points? : {higher}"); 
            // TODO 4: use points++ and ++points in two separate expressions
            int exp1 = points++;
            Console.WriteLine($"points++ is :{exp1}; points is : {points}");
            int exp2 = ++points;
            Console.WriteLine($"++points is :{exp2}; points is : {points}");

            Console.WriteLine("------Task 1 Completed---------");

            // ---- Task 2 ----
            int marks = 72;                  // TODO 1: change these two values to test
            int attendance = 80;

            // TODO 2: grade A for 80+, B for 65–79, C for 50–64, otherwise Fail
            string grade = "";
            if (marks >= 80) 
            {
                grade = "A";
            }
            else if (marks < 80 && marks >= 65)
            {
                grade = "B";
            }
            else if (marks < 65 && marks>=50)
            {
                grade = "C";
            }
            else
            {
                grade = "Fail";
            }

            // TODO 3: eligible when marks >= 50 AND attendance >= 75
            bool isEligible = false;
            if (marks >= 50 && attendance >= 75)
            {
                isEligible = true;
            }

            Console.WriteLine($"Marks: {marks}, Attendance: {attendance}");
            Console.WriteLine($"Grade: {grade}");
            Console.WriteLine($"Pass eligible: {isEligible}");

            Console.WriteLine("------Task 2 Completed---------");

            // ---- Task 3 ----
            int choice = 2;                  // TODO 1: test with 1, 3 and 9
            Console.WriteLine("Library Menu");
            Console.WriteLine("1. Borrow   2. Return   3. Renew");
            Console.WriteLine($"Selected choice: {choice}");

            // TODO 2: switch on choice with cases 1, 2, 3 and a default
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You selected borrow.");
                    break;
                case 2:
                    Console.WriteLine("You selected return.");
                    break;
                case 3: 
                    Console.WriteLine("You selected borrow.");
                    break;
                default:
                    Console.WriteLine("Invalid CHoice");
                    break;
            }
            // TODO 3: ?? displays "Guest"
            string? userName = null; 
            string displayName = userName ?? "Guest";
            Console.WriteLine($"Display name: {displayName}");

        
            // TODO 4: ??= assigns "Guest" only when userName is nullName ??= "Guest";
            userName ??= "Guest";
            Console.WriteLine($"userName after ??=: {userName}");        
            
            Console.WriteLine("------Task 3 Completed---------");

            // ---- Task 4 ----
            int[] dailyAttendance = { 20, 22, 21, 24, 23 }; // TODO 1: Monday to Friday
            int total = 0;

            // TODO 2: foreach — print each value and add it to total
            foreach (int present in dailyAttendance)
            {
                Console.WriteLine($"Attendance: {present}");
                total = total + present;
            }
            
            // TODO 3: for — print "Day 1: 20" through "Day 5: 23"
            for (int i = 0; i<=dailyAttendance.Length; i++)
            {
                Console.WriteLine($"Day{i+1} : {dailyAttendance[i]}");
            }
            // TODO 4: while — count down from 3 to 1
            int countdown = 3;
            while (countdown >= 1)
            {
                Console.WriteLine(countdown);
                countdown--;
            }
            // TODO 5: do-while — print "Attendance recorded" once with runAgain = false

        }
    }
}
