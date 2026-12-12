using System;

namespace StudentManagementSystem
{
    // Student class for managing student information
    class Student
    {
        // Private fields
        private int code;
        private int age;
        private int studentId;
        private double average;
        private int[] grades;

        // Property for Name with Auto Property
        public string Name { get; set; }

        // Property for Code
        public int Code
        {
            get { return code; }
            set { code = value; }
        }

        // Property for Age with validation
        public int Age
        {
            get { return age; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: Age cannot be negative!");
                    age = 0;
                }
                else
                {
                    age = value;
                }
            }
        }

        // Read-only Property for StudentId
        public int StudentId
        {
            get { return studentId; }
        }

        // Property for Average with private set
        public double Average
        {
            get { return average; }
            private set { average = value; }
        }

        // Static field for counting created students
        public static int CreatedCount { get; private set; }

        // Constructor without parameters with default values
        public Student()
        {
            this.studentId = ++CreatedCount;
            this.Name = "Unknown";
            this.Age = 18;
            this.grades = new int[0];
        }

        // Constructor with two parameters
        public Student(string name, int age) : this()
        {
            this.Name = name;
            this.Age = age;
        }

        // Constructor with four parameters
        public Student(int studentId, string name, int age, int[] grades) : this(name, age)
        {
            this.studentId = studentId;
            CreatedCount = Math.Max(CreatedCount, studentId);
            this.grades = grades;
            CalculateAverage();
        }

        // Method to display student information
        public void ShowInfo()
        {
            Console.WriteLine("\n========== Student Information ==========");
            Console.WriteLine("Student ID: {0}", StudentId);
            Console.WriteLine("Name: {0}", Name);
            Console.WriteLine("Age: {0}", Age);
            Console.WriteLine("Average: {0:F2}", Average);
            Console.WriteLine("=========================================");
        }

        // Method to set grades
        public void SetGrades(int[] grades)
        {
            this.grades = grades;
            CalculateAverage();
        }

        // Method to get grades
        public int[] GetGrades()
        {
            return grades;
        }

        // Method to calculate average
        public void CalculateAverage()
        {
            if (grades == null || grades.Length == 0)
            {
                Average = 0;
                return;
            }

            double sum = 0;
            foreach (int grade in grades)
            {
                sum += grade;
            }
            Average = sum / grades.Length;
        }

        // Method to show pass/fail status
        public void ShowStatus()
        {
            if (Average >= 10)
            {
                Console.WriteLine("Student {0} with average {1:F2} has passed.", Name, Average);
            }
            else
            {
                Console.WriteLine("Student {0} with average {1:F2} has failed.", Name, Average);
            }
        }

        // Method to change age
        public void ChangeAge(int newAge)
        {
            Age = newAge;
            Console.WriteLine("Student age changed to {0}.", Age);
        }
    }

    // Static class to help with grade management
    static class GradeHelper
    {
        // Display grade array
        public static void PrintGrades(int[] grades)
        {
            if (grades == null || grades.Length == 0)
            {
                Console.WriteLine("No grades recorded.");
                return;
            }

            Console.Write("Grades: ");
            foreach (int grade in grades)
            {
                Console.Write("{0} ", grade);
            }
            Console.WriteLine();
        }

        // Find maximum grade
        public static int GetMax(int[] grades)
        {
            if (grades == null || grades.Length == 0)
            {
                return 0;
            }

            int max = grades[0];
            foreach (int grade in grades)
            {
                if (grade > max)
                {
                    max = grade;
                }
            }
            return max;
        }

        // Find minimum grade
        public static int GetMin(int[] grades)
        {
            if (grades == null || grades.Length == 0)
            {
                return 0;
            }

            int min = grades[0];
            foreach (int grade in grades)
            {
                if (grade < min)
                {
                    min = grade;
                }
            }
            return min;
        }

        // Method Overloading - Add two integers
        public static int Add(int a, int b)
        {
            return a + b;
        }

        // Method Overloading - Add two doubles
        public static double Add(double a, double b)
        {
            return a + b;
        }
    }
}
