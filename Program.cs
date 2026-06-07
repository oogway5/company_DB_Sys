using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ConsoleApp3.Models; 

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n=== Company Database Manager ===");
                Console.WriteLine("1. Add Department");
                Console.WriteLine("2. Add Employee");
                Console.WriteLine("3. Add Project");
                Console.WriteLine("4. Assign Employee to Project (Add Role)");
                Console.WriteLine("5. Display Departments");
                Console.WriteLine("6. Display Employees");
                Console.WriteLine("7. Display Projects");
                Console.WriteLine("8. Display Employee Projects (Roles)");
                Console.WriteLine("9. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddDepartment(); break;
                    case "2": AddEmployee(); break;
                    case "3": AddProject(); break;
                    case "4": AddEmployeeProject(); break;
                    case "5": DisplayDepartments(); break;
                    case "6": DisplayEmployees(); break;
                    case "7": DisplayProjects(); break;
                    case "8": DisplayEmployeeProjects(); break;
                    case "9": return;
                    default: Console.WriteLine("Invalid choice. Please try again."); break;
                }
            }
        }

        // ----------------------------------------------------
        // Create (Insert) Methods
        // ----------------------------------------------------

        static void AddDepartment()
        {
            using var context = new CompanyDbContext();

            Console.Write("Enter Department Name: ");
            string name = Console.ReadLine();

            var dept = new Department { Name = name };

            context.Departments.Add(dept);
            context.SaveChanges();
            Console.WriteLine("Department added successfully!");
        }

        static void AddEmployee()
        {
            using var context = new CompanyDbContext();

            Console.Write("Enter First Name: ");
            string fName = Console.ReadLine();

            Console.Write("Enter Last Name: ");
            string lName = Console.ReadLine();

            Console.Write("Enter Department ID for this Employee: ");
            int deptId = int.Parse(Console.ReadLine());

            var emp = new Employee
            {
                FirstName = fName,
                LastName = lName,
                DepartmentId = deptId
            };

            context.Employees.Add(emp);
            context.SaveChanges();
            Console.WriteLine("Employee added successfully!");
        }

        static void AddProject()
        {
            using var context = new CompanyDbContext();

            Console.Write("Enter Project Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Start Date (yyyy-mm-dd): ");
            DateOnly startDate = DateOnly.Parse(Console.ReadLine());

            Console.Write("Enter End Date (yyyy-mm-dd) or press Enter to leave blank: ");
            string endDateInput = Console.ReadLine();
            DateOnly? endDate = string.IsNullOrWhiteSpace(endDateInput) ? null : DateOnly.Parse(endDateInput);

            var proj = new Project
            {
                Name = name,
                StartDate = startDate,
                EndDate = endDate
            };

            context.Projects.Add(proj);
            context.SaveChanges();
            Console.WriteLine("Project added successfully!");
        }

        static void AddEmployeeProject()
        {
            using var context = new CompanyDbContext();

            Console.Write("Enter Employee ID: ");
            int empId = int.Parse(Console.ReadLine());

            Console.Write("Enter Project ID: ");
            int projId = int.Parse(Console.ReadLine());

            Console.Write("Enter Role (e.g., Lead Developer): ");
            string role = Console.ReadLine();

            var empProj = new EmployeeProject
            {
                EmployeeId = empId,
                ProjectId = projId,
                Role = role
            };

            context.EmployeeProjects.Add(empProj);
            context.SaveChanges();
            Console.WriteLine("Employee assigned to project successfully!");
        }

        // ----------------------------------------------------
        // Read (Select) Methods
        // ----------------------------------------------------

        static void DisplayDepartments()
        {
            using var context = new CompanyDbContext();

            var departments = context.Departments.AsNoTracking().ToList();

            Console.WriteLine("\n--- Departments List ---");
            foreach (var d in departments)
            {
                Console.WriteLine($"ID: {d.DepartmentId} | Name: {d.Name}");
            }
        }

        static void DisplayEmployees()
        {
            using var context = new CompanyDbContext();

            var employees = context.Employees
                                   .Include(e => e.Department)
                                   .AsNoTracking()
                                   .ToList();

            Console.WriteLine("\n--- Employees List ---");
            foreach (var e in employees)
            {
                string deptName = e.Department != null ? e.Department.Name : "Unknown";
                Console.WriteLine($"ID: {e.EmployeeId} | Name: {e.FirstName} {e.LastName} | Dept: {deptName}");
            }
        }

        static void DisplayProjects()
        {
            using var context = new CompanyDbContext();

            var projects = context.Projects.AsNoTracking().ToList();

            Console.WriteLine("\n--- Projects List ---");
            foreach (var p in projects)
            {
                string endDate = p.EndDate.HasValue ? p.EndDate.Value.ToString() : "Ongoing (No End Date)";
                Console.WriteLine($"ID: {p.ProjectId} | Name: {p.Name} | Start: {p.StartDate} | End: {endDate}");
            }
        }

        static void DisplayEmployeeProjects()
        {
            using var context = new CompanyDbContext();

            var empProjects = context.EmployeeProjects
                                     .Include(ep => ep.Employee)
                                     .Include(ep => ep.Project)
                                     .AsNoTracking()
                                     .ToList();

            Console.WriteLine("\n--- Employee Roles in Projects ---");
            foreach (var ep in empProjects)
            {
                string empName = ep.Employee != null ? $"{ep.Employee.FirstName} {ep.Employee.LastName}" : "Unknown";
                string projName = ep.Project != null ? ep.Project.Name : "Unknown";

                Console.WriteLine($"Employee: {empName} | Project: {projName} | Role: {ep.Role}");
            }
        }
    }
}