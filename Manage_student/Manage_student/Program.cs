
using System;
using System.Collections.Generic;
using System.Linq;
using Manage_student;

class Program
{
    static void Main()
    {


        while (true)
        {
            Student.ShowMenu();

            Console.Write("\nEnter your choice: ");
            int.TryParse(Console.ReadLine(), out int choice);

            if (choice == 1)
            {
                Student.AddGrade();
            }
            else if (choice == 2)
            {
                Student.RemoveGrade();
            }
            else if (choice == 3)
            {
                Student.SearchGrade();
            }
            else if (choice == 4)
            {
                Student.SortGrades();
            }
            else if (choice == 5)
            {
                Student.ShowStatistics();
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
}
