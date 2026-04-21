using Microsoft.VisualBasic;
using System;

namespace StudentMark
{
    class Program
    {
        int Mark1;
        int Mark2;
        int Mark3;

        static void Main(string[] args)
        {
            //User Input
            Console.Write("Enter student name: ");
            string StudentName = Console.ReadLine();

            /*int Mark1 = 85;
            int Mark2 = 90;
            int Mark3 = 95;*/

            try
            {
                Console.Write("Enter mark for Subject 1: ");
                int Mark1 = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter mark for Subject 2: ");
                int Mark2 = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter mark for Subject 3: ");
                int Mark3 = Convert.ToInt32(Console.ReadLine());

                int TotalMarks = Mark1 + Mark2 + Mark3;
                double Average = TotalMarks / 3.0;
                Average = Math.Round(Average, 2);

                Console.WriteLine("\n===== STUDENT RESULTS =====");
                Console.WriteLine("Student Name: " + StudentName);
                Console.WriteLine("Total Marks: " + TotalMarks);
                Console.WriteLine("Average Marks: " + Average);

                if (Average >= 50)
                {
                    Console.WriteLine("Result : PASS");
                }
                else
                {
                    Console.WriteLine("Result : FAIL");
                }

                Console.WriteLine("Result Issued At: " + DateTime.Now.ToString("dd MMM yyy HH:mm:ss"));
            }
            catch
            {
                Console.WriteLine("Invalid Input! Please enter a valid number");
            }
        }
    }
}