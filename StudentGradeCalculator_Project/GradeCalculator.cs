using System;

namespace StudentGradeCalculator
{
    public class GradeCalculator
    {
        // Properties
        public string StudentName { get; set; }
        public int[] Grades { get; set; }

        // Calculates and returns the average grade
        public double CalculateAverage()
        {
            if (Grades == null || Grades.Length == 0) return 0;
            
            int sum = 0;
            foreach (int grade in Grades)
            {
                sum += grade;
            }
            return (double)sum / Grades.Length;
        }

        // Returns the letter grade based on average
        public string GetLetterGrade()
        {
            double average = CalculateAverage();

            if (average >= 90) return "A";
            if (average >= 80) return "B";
            if (average >= 70) return "C";
            if (average >= 60) return "D";
            return "F";
        }

        // Returns the highest grade in the array
        public int GetHighestGrade()
        {
            if (Grades == null || Grades.Length == 0) return 0;
            int highest = Grades[0];
            foreach (int grade in Grades)
            {
                if (grade > highest) highest = grade;
            }
            return highest;
        }

        // Returns the lowest grade in the array
        public int GetLowestGrade()
        {
            if (Grades == null || Grades.Length == 0) return 0;
            int lowest = Grades[0];
            foreach (int grade in Grades)
            {
                if (grade < lowest) lowest = grade;
            }
            return lowest;
        }

        // Prints a formatted report
        public void DisplayGradeReport()
        {
            Console.WriteLine("\n===== GRADE REPORT =====");
            Console.WriteLine($"Student: {StudentName}");
            
            Console.Write("All Grades: ");
            if (Grades != null)
            {
                Console.WriteLine(string.Join(" ", Grades));
            }

            Console.WriteLine($"Average Grade: {CalculateAverage():F2}");
            Console.WriteLine($"Letter Grade: {GetLetterGrade()}");
            Console.WriteLine($"Highest Grade: {GetHighestGrade()}");
            Console.WriteLine($"Lowest Grade: {GetLowestGrade()}");
        }
    }
}
