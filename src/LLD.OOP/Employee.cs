using System;
using System.Collections.Generic;
using System.Text;

namespace LLD.OOP
{
    public class Employee
    {
        int EmployeeId;
        public string Name { get; set; }
        public string Department { get; set; }
        decimal _salary;
        public decimal Salary
        {
            get
            {
                return _salary;
            }
            set
            {
                if (value < 0) 
                {
                    throw new ArgumentException("Salary cannot be negative.");
                }

                _salary = value;
            }
        }

        // Constructor 1
        public Employee()
            : this(0, "Unknown", "Not Assigned", 0)
        {
        }

        // Constructor 2
        public Employee(int employeeId, string name)
            : this(employeeId, name, "Not Assigned", 0)
        {
        }

        // Constructor 3 - Main constructor
        public Employee(
            int employeeId,
            string name,
            string department,
            decimal salary)
        {
            EmployeeId = employeeId;
            Name = name;
            Department = department;
            Salary = salary;
        }

        public void DisplayDetails()
        {
            Console.WriteLine("EmployeeId {0}", EmployeeId);
            Console.WriteLine("Name {0}", Name);
            Console.WriteLine("Department {0}", Department);
            Console.WriteLine("Monthly Salary {0}", Salary);
            Console.WriteLine("Annual Salary {0}", CalculateAnnualSalary(Salary));
        }

        public decimal CalculateAnnualSalary(decimal monthlySalary) 
        { 
            return monthlySalary * 12;
        }
    }
}
