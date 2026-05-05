using System;

namespace StudentGradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a GradeCalculator object for John Smith
            GradeCalculator john = new GradeCalculator
            {
                StudentName = "John Smith",
                Grades = new int[] { 85, 90, 78, 92, 88, 76, 95 }
            };

            // Display the grade report
            john.DisplayGradeReport();

            // Calculate and display additional statistics
            double avg = john.CalculateAverage();
            int aboveCount = 0;
            int belowCount = 0;

            foreach (int grade in john.Grades)
            {
                if (grade > avg) aboveCount++;
                if (grade < avg) belowCount++;
            }

            int range = john.GetHighestGrade() - john.GetLowestGrade();

            Console.WriteLine("\nStatistics:");
            Console.WriteLine($"Grades Above Average: {aboveCount}");
            Console.WriteLine($"Grades Below Average: {belowCount}");
            Console.WriteLine($"Grade Range: {range} points");

            // Test with at least 2 different students
            Console.WriteLine("\n--- Testing Second Student ---");
            GradeCalculator jane = new GradeCalculator
            {
                StudentName = "Jane Doe",
                Grades = new int[] { 70, 65, 82, 55, 60 }
            };
            jane.DisplayGradeReport();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
