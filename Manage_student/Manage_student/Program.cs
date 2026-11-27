
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<double> grades = new List<double>();

    static void Main()
    {
        while (true)
        {
            ShowMenu();

            Console.Write("\nEnter your choice: ");
            int.TryParse(Console.ReadLine(), out int choice);

            if (choice == 1)
            {
                AddGrade();
            }
            else if (choice == 2)
            {
                RemoveGrade();
            }
            else if (choice == 3)
            {
                SearchGrade();
            }
            else if (choice == 4)
            {
                SortGrades();
            }
            else if (choice == 5)
            {
                ShowStatistics();
            }
            else if (choice == 6)
            {
                Console.WriteLine("Goodbye!");
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice!");
            }
        }
    }

    // Show menu
    static void ShowMenu()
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
    static void AddGrade()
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
    static void RemoveGrade()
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
    static void SearchGrade()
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
    static void SortGrades()
    {
        grades.Sort();

        Console.WriteLine("\nSorted grades:");

        foreach (double grade in grades)
        {
            Console.WriteLine(grade);
        }
    }

    // Show statistics
    static void ShowStatistics()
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
