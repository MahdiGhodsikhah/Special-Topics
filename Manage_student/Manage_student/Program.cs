
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<double> grades = new List<double>();

        while (true)
        {
            Console.WriteLine("\n===== Student Grades =====");
            Console.WriteLine("1. Add a grade");
            Console.WriteLine("2. Remove a grade");
            Console.WriteLine("3. Search for a grade");
            Console.WriteLine("4. Sort");
            Console.WriteLine("5. Show statistics");
            Console.WriteLine("6. Exit");

            Console.Write("Enter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            // 1. Add a grade
            if (choice == 1)
            {
                Console.Write("Enter a grade: ");
                double grade = Convert.ToDouble(Console.ReadLine());

                grades.Add(grade);

                Console.WriteLine("Grade added successfully!");
            }

            // 2. Remove a grade
            else if (choice == 2)
            {
                Console.Write("Enter grade to remove: ");
                double grade = Convert.ToDouble(Console.ReadLine());

                if (grades.Remove(grade))
                {
                    Console.WriteLine("Grade removed successfully!");
                }
                else
                {
                    Console.WriteLine("Grade not found!");
                }
            }

            // 3. Search for a grade
            else if (choice == 3)
            {
                Console.Write("Enter grade to search: ");
                double grade = Convert.ToDouble(Console.ReadLine());

                if (grades.Contains(grade))
                {
                    Console.WriteLine("Grade found!");
                }
                else
                {
                    Console.WriteLine("Grade not found!");
                }
            }

            // 4. Sort grades
            else if (choice == 4)
            {
                grades.Sort();

                Console.WriteLine("Sorted grades:");

                foreach (double g in grades)
                {
                    Console.WriteLine(g);
                }
            }

            // 5. Show statistics
            else if (choice == 5)
            {
                if (grades.Count == 0)
                {
                    Console.WriteLine("No grades available!");
                }
                else
                {
                    Console.WriteLine("Minimum: " + grades.Min());
                    Console.WriteLine("Maximum: " + grades.Max());
                    Console.WriteLine("Average: " + grades.Average());
                }
            }

            // 6. Exit
            else if (choice == 6)
            {
                Console.WriteLine("Goodbye!");
                break;
            }

            // Invalid choice
            else
            {
                Console.WriteLine("Invalid choice! Try again.");
            }
        }
    }
}
