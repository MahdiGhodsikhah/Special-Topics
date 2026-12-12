using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manage_student
{
    internal class Student
    {
        public static List<double> grades = new List<double>();


        public static void ShowMenu()
        {
            Console.WriteLine("\n===== Student Grades =====");
            Console.WriteLine("1. Add a grade");
            Console.WriteLine("2. Remove a grade");
            Console.WriteLine("3. Search for a grade");
            Console.WriteLine("4. Sort");
            Console.WriteLine("5. Show statistics");
            Console.WriteLine("6. Exit");
        }

        // Add grade
        public static void AddGrade()
        {
            Console.Write("\nEnter a grade: ");

            if (double.TryParse(Console.ReadLine(), out double grade))
            {
                grades.Add(grade);
                Console.WriteLine("Grade added successfully!");
            }
            else
            {
                Console.WriteLine("Invalid grade!");
            }
        }

        // Remove grade
        public static void RemoveGrade()
        {
            Console.Write("\nEnter grade to remove: ");

            if (double.TryParse(Console.ReadLine(), out double grade))
            {
                if (grades.Remove(grade))
                {
                    Console.WriteLine("Grade removed successfully!");
                }
                else
                {
                    Console.WriteLine("Grade not found!");
                }
            }
            else
            {
                Console.WriteLine("Invalid grade!");
            }
        }

        // Search grade
        public static void SearchGrade()
        {
            Console.Write("\nEnter grade to search: ");

            if (double.TryParse(Console.ReadLine(), out double grade))
            {
                if (grades.Contains(grade))
                {
                    Console.WriteLine("Grade found!");
                }
                else
                {
                    Console.WriteLine("Grade not found!");
                }
            }
            else
            {
                Console.WriteLine("Invalid grade!");
            }
        }

        // Sort grades
        public static void SortGrades()
        {
            grades.Sort();

            Console.WriteLine("\nSorted grades:");

            foreach (double grade in grades)
            {
                Console.WriteLine(grade);
            }
        }

        // Show statistics
        public static void ShowStatistics()
        {
            if (grades.Count == 0)
            {
                Console.WriteLine("No grades available!");
            }
            else
            {
                Console.WriteLine("\nMinimum: " + grades.Min());
                Console.WriteLine("Maximum: " + grades.Max());
                Console.WriteLine("Average: " + grades.Average());
            }
        }
    }
}
