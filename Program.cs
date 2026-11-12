using System;
using System.Collections.Generic;
using System.Linq;

namespace AgasidJoaquinCarloEPHRS
{
    public class Employee
    {
        public int Id { get; set; } // Column 1
        public string FirstName { get; set; } // Column 2
        public string LastName { get; set; } // Column 3
        public string Department { get; set; } // Column 4
        public string JobTitle { get; set; } // Column 5
        public decimal MonthlySalary { get; set; } // Column 6
        public double TaxRate { get; set; } // Column 7
        public DateTime HireDate { get; set; } // Column 8
        public bool IsActive { get; set; } // Column 9
        public string Email { get; set; } // Column 10
    }

    class Program
    {
        // Start list with 0 pre-defined records
        static List<Employee> employees = new List<Employee>();
        static int nextId = 1001;

        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.Clear();
<<<<<<< HEAD
                Console.WriteLine("=== EPHRS ===");
=======
                Console.WriteLine("=== Employee Payroll & HR Management System ===");
>>>>>>> AgasidJoaquin
                Console.WriteLine("1. Create (Add Employee)");
                Console.WriteLine("2. Read (View All Employees)");
                Console.WriteLine("3. Update Employee");
                Console.WriteLine("4. Delete Employee");
                Console.WriteLine("5. Exit");
                Console.Write("\nSelect an option: ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        CreateEmployee();
                        break;
                    case "2":
                        ReadEmployees();
                        break;
                    case "3":
                        UpdateEmployee();
                        break;
                    case "4":
                        DeleteEmployee();
                        break;
                    case "5":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                }
            }
        }

        static void CreateEmployee()
        {
            Console.WriteLine("--- Add New Employee ---");
            Employee newEmployee = new Employee();
            newEmployee.Id = nextId++;

            Console.Write("Enter First Name: ");
            newEmployee.FirstName = Console.ReadLine();

            Console.Write("Enter Last Name: ");
            newEmployee.LastName = Console.ReadLine();

            Console.Write("Enter Department: ");
            newEmployee.Department = Console.ReadLine();

            Console.Write("Enter Job Title: ");
            newEmployee.JobTitle = Console.ReadLine();

            Console.Write("Enter Monthly Salary: ");
            decimal.TryParse(Console.ReadLine(), out decimal salary);
            newEmployee.MonthlySalary = salary;

            Console.Write("Enter Tax Rate (n.nn): ");
            double.TryParse(Console.ReadLine(), out double taxRate);
            newEmployee.TaxRate = taxRate;

            Console.Write("Enter Hire Date (yyyy-MM-dd): ");
            DateTime.TryParse(Console.ReadLine(), out DateTime hireDate);
            newEmployee.HireDate = hireDate;

            Console.Write("Is Active? (true/false): ");
            bool.TryParse(Console.ReadLine(), out bool isActive);
            newEmployee.IsActive = isActive;

            Console.Write("Enter Email: ");
            newEmployee.Email = Console.ReadLine();

            employees.Add(newEmployee);
            Console.WriteLine("\nEmployee added successfully!");
        }

        static void ReadEmployees()
        {
            Console.WriteLine("--- Employee List ---");
            if (employees.Count == 0)
            {
                Console.WriteLine("No employees found.");
                return;
            }
            else
            {
                Console.WriteLine("{0, -5} {1, -15} {2, -15} {3, -15} {4, -20} {5, -10} {6, -10} {7, -12} {8, -8} {9, -25}", 
                    "ID", "First Name", "Last Name", "Department", "Job Title", "Salary", "Tax Rate", "Hire Date", "Active", "Email");
                foreach (var emp in employees)
                {
                    Console.WriteLine("{0, -5} {1, -15} {2, -15} {3, -15} {4, -20} {5, -10} {6, -10} {7, -12} {8, -8} {9, -25}", 
                        emp.Id, emp.FirstName, emp.LastName, emp.Department, emp.JobTitle, emp.MonthlySalary.ToString("C"), emp.TaxRate.ToString("P"), emp.HireDate.ToString("d"), emp.IsActive.ToString(), emp.Email);
                }
            }
            
        }

        static void UpdateEmployee()
        {
            ReadEmployees();
            Console.Write("\nEnter the ID of the employee to update: ");
            int.TryParse(Console.ReadLine(), out int id);
            Employee empToUpdate = employees.FirstOrDefault(e => e.Id == id);

            if (empToUpdate != null)
            {
                Console.Write("Enter First Name (leave blank to keep current): ");
                string firstName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(firstName)) empToUpdate.FirstName = firstName;

                Console.Write("Enter Last Name (leave blank to keep current): ");
                string lastName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(lastName)) empToUpdate.LastName = lastName;

                Console.Write("Enter Department (leave blank to keep current): ");
                string department = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(department)) empToUpdate.Department = department;

                Console.Write("Enter Job Title (leave blank to keep current): ");
                string jobTitle = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(jobTitle)) empToUpdate.JobTitle = jobTitle;

                Console.Write("Enter Monthly Salary (leave blank to keep current): ");
                   string salaryInput = Console.ReadLine();
                if (decimal.TryParse(salaryInput, out decimal salary)) empToUpdate.MonthlySalary = salary;

                Console.Write("Enter Tax Rate (n.nn) (leave blank to keep current): ");
                string taxRateInput = Console.ReadLine();
                if (double.TryParse(taxRateInput, out double taxRate)) empToUpdate.TaxRate = taxRate;

                Console.Write("Enter Hire Date (yyyy-MM-dd) (leave blank to keep current): ");
                string hireDateInput = Console.ReadLine();
                if (DateTime.TryParse(hireDateInput, out DateTime hireDate)) empToUpdate.HireDate = hireDate;

                Console.Write("Is Active? (true/false) (leave blank to keep current): ");
                string isActiveInput = Console.ReadLine();
                if (bool.TryParse(isActiveInput, out bool isActive)) empToUpdate.IsActive = isActive;

                Console.Write("Enter Email (leave blank to keep current): ");
                string email = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(email)) empToUpdate.Email = email;

                Console.WriteLine("\nEmployee updated successfully!");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
        }

        static void DeleteEmployee()
        {
            ReadEmployees();
            Console.Write("\nEnter the ID of the employee to delete: ");
            int.TryParse(Console.ReadLine(), out int id);
            Employee empToDelete = employees.FirstOrDefault(e => e.Id == id);

            if (empToDelete != null)
            {
                employees.Remove(empToDelete);
                Console.WriteLine("\nEmployee deleted successfully!");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
        }
    }   
}