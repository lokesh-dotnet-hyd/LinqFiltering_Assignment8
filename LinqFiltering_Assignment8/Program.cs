using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqFiltering_Assignment8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // List of employees with Id, Name, Department, Salary, and DepartmentId
            List<Employee> employees = new List<Employee>()
            {
                new Employee{Id=1,Name="John",Department="IT",salary=60000,DepartmentId=1},
                new Employee{Id=2,Name="Sarah",Department="HR",salary=50000,DepartmentId=2},
                new Employee{Id=3,Name="Steve",Department="IT",salary=70000,DepartmentId=1},
                new Employee{Id=4,Name="Anna",Department="Finance",salary=80000,DepartmentId=3},
                new Employee{Id=5,Name="Mike",Department="Finance",salary=65000,DepartmentId=3},
                new Employee{Id=6,Name="John",Department="IT",salary=60000,DepartmentId=1},
            };

            // List of departments with DepartmentId and DepartmentName
            List<Department> departments = new List<Department>()
            {
                new Department{DepartmentId=1,DepartmentName="IT"},
                new Department{DepartmentId=2,DepartmentName="HR"},
                new Department{DepartmentId=3,DepartmentName="Finance"}
            };

            // Filter employees with salary greater than 60000
            var empsal = employees.Where(x => x.salary > 60000);
            Console.WriteLine("1.Employees With Salary > 60000");

            // Display employee names and their salaries from filtered list
            foreach (var emp in empsal)
            {
                Console.WriteLine(emp.Name + " " + emp.salary);
            }
            Console.WriteLine();

            Console.WriteLine("2.Employee Names And Salaries");
            // Select only Id and Name of all employees
            var emps = employees.Select(e => new Employee { salary = e.salary, Name = e.Name });

            // Display employee Id and Name
            foreach (var emp in emps)
            {
                Console.WriteLine(emp.Name+ " " + emp.salary);
            }
            Console.WriteLine();
            Console.WriteLine("3.Employee Sorted By Salaries");
            // Sort employees by Name ascending
            var sortempByName = employees.OrderBy(e => e.Name);

            // Then sort employees by salary descending
            var sortempBySal = sortempByName.OrderByDescending(e => e.salary);

            // Display employee names and salaries after sorting
            foreach (var emp in sortempBySal)
            {
                Console.WriteLine(emp.Name + " " + emp.salary);
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Employees Group By Department");

            // Group employees by their Department name
            var grpempDep = employees.GroupBy(e => e.Department);

            // Display department name and employee names under that department
            foreach (var group in grpempDep)
            {
                Console.WriteLine($"Department: {group.Key}");
                foreach (var employee in group)
                {
                    Console.WriteLine($" - {employee.Name}");
                }
            }
            Console.WriteLine();
            Console.WriteLine();
           

            // Perform an inner join between employees and departments on DepartmentId
            var query = employees.Join(
                departments,
                emp => emp.Id,          // Join on Employee.Id (this looks like a mistake, should be DepartmentId)
                dept => dept.DepartmentId,
                (emp, dept) => new
                {
                    EmployeeName = emp.Name,
                    DepartmentName = dept.DepartmentName
                });

            Console.WriteLine("Joined Data :");
            // Display employee name and their corresponding department name
            foreach (var item in query)
            {
                Console.WriteLine(item.EmployeeName +" "+ item.DepartmentName);
            }
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Distinct Employee Name");

            var Distinct = employees.Distinct();
            foreach (Employee emp in Distinct)
            {
                Console.Write(emp.Name + ", ");
            }
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine("Pagination (Page2)");
            var pagination = employees.Skip(2).Take(2);
            foreach (Employee emp in pagination)
            {
                Console.WriteLine("Employee " + emp.Id + ": " + emp.Name);

            }
        }
    }
}
