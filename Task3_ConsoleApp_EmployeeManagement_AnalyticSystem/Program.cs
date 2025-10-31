using System;
using System.Collections.Generic;
using System.Linq;
using Task3_ConsoleApp_EmployeeManagement_AnalyticSystem;



class Program
{
    static List<Employee> employees = new List<Employee>();

    static void Main()
    {
        SeedEmployees(); // add sample data
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n===== Employee Management & Analytics System =====");
            Console.WriteLine("1. View All Employees");
            Console.WriteLine("2. Filter: Employees with Salary > 50,000");
            Console.WriteLine("3. Sort: Employees by Experience (Descending)");
            Console.WriteLine("4. Group: Employees by Department");
            Console.WriteLine("5. Aggregate: Salary Statistics");
            Console.WriteLine("6. Projection: Name & Department Only");
            Console.WriteLine("7. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1": ViewAllEmployees(); break;
                case "2": FilterHighSalary(); break;
                case "3": SortByExperience(); break;
                case "4": GroupByDepartment(); break;
                case "5": SalaryStatistics(); break;
                case "6": ProjectionExample(); break;
                case "7": exit = true; Console.WriteLine("Exiting... Goodbye!"); break;
                default: Console.WriteLine("Invalid choice. Please try again!"); break;
            }
        }
    }

    // 🔹 Seed 10 sample employees
    static void SeedEmployees()
    {
        employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Alice", Department = "HR", Salary = 60000, Experience = 5 },
            new Employee { Id = 2, Name = "Bob", Department = "IT", Salary = 75000, Experience = 8 },
            new Employee { Id = 3, Name = "Charlie", Department = "Finance", Salary = 50000, Experience = 4 },
            new Employee { Id = 4, Name = "David", Department = "IT", Salary = 95000, Experience = 10 },
            new Employee { Id = 5, Name = "Eva", Department = "Sales", Salary = 45000, Experience = 3 },
            new Employee { Id = 6, Name = "Frank", Department = "Finance", Salary = 70000, Experience = 6 },
            new Employee { Id = 7, Name = "Grace", Department = "HR", Salary = 52000, Experience = 4 },
            new Employee { Id = 8, Name = "Hannah", Department = "Sales", Salary = 65000, Experience = 7 },
            new Employee { Id = 9, Name = "Ivan", Department = "IT", Salary = 40000, Experience = 2 },
            new Employee { Id = 10, Name = "Julia", Department = "Finance", Salary = 88000, Experience = 9 }
        };
    }

    // 🔹 View all employees
    static void ViewAllEmployees()
    {
        Console.WriteLine("===== All Employees =====");
        foreach (var e in employees)
        {
            Console.WriteLine($"ID: {e.Id}, Name: {e.Name}, Dept: {e.Department}, Salary: Rs.{e.Salary}, Exp: {e.Experience} yrs");
        }
    }

    // 🔹 Filter: Salary > 50,000
    static void FilterHighSalary()
    {
        var result = employees.Where(e => e.Salary > 50000);

        Console.WriteLine("===== Employees with Salary > Rs.50,000 =====");
        foreach (var e in result)
        {
            Console.WriteLine($"Name: {e.Name}, Dept: {e.Department}, Salary: Rs.{e.Salary}");
        }
    }

    // 🔹 Sort by Experience (Descending)
    static void SortByExperience()
    {
        var sorted = employees.OrderByDescending(e => e.Experience);

        Console.WriteLine("===== Employees Sorted by Experience (Descending) =====");
        foreach (var e in sorted)
        {
            Console.WriteLine($"Name: {e.Name}, Experience: {e.Experience} yrs, Salary: Rs.{e.Salary}");
        }
    }

    // 🔹 Group by Department and Count
    static void GroupByDepartment()
    {
        var groups = employees.GroupBy(e => e.Department);

        Console.WriteLine("===== Employees Grouped by Department =====");
        foreach (var group in groups)
        {
            Console.WriteLine($"\nDepartment: {group.Key} ({group.Count()} employees)");
            foreach (var e in group)
            {
                Console.WriteLine($"  - {e.Name} (Salary: Rs.{e.Salary}, Exp: {e.Experience} yrs)");
            }
        }
    }

    // 🔹 Aggregate: Salary statistics
    static void SalaryStatistics()
    {
        decimal highest = employees.Max(e => e.Salary);
        decimal lowest = employees.Min(e => e.Salary);
        decimal average = employees.Average(e => e.Salary);

        Console.WriteLine("===== Salary Statistics =====");
        Console.WriteLine($"Highest Salary: Rs.{highest}");
        Console.WriteLine($"Lowest Salary: Rs.{lowest}");
        Console.WriteLine($"Average Salary: Rs.{average:F2}");
    }

    // 🔹 Projection: Select Name & Department only
    static void ProjectionExample()
    {
        var projection = employees.Select(e => new { e.Name, e.Department });

        Console.WriteLine("===== Employee Names & Departments =====");
        foreach (var e in projection)
        {
            Console.WriteLine($"Name: {e.Name}, Department: {e.Department}");
        }
    }
}
