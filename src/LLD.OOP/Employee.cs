using System;
using System.Collections.Generic;
using System.Text;

namespace LLD.OOP
{
    public class Employee
    {
        public int EmployeeId { get; }

        private string _name = string.Empty;
        public string Name 
        { 
            get
            {
                return _name;
            }
            set 
            {
                if(string.IsNullOrEmpty(value))
                    throw new ArgumentNullException("Name cannot be null or empty.");
                _name = value;
            }
        }

        private string _department = string.Empty;
        public string Department {
            get { return _department; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentNullException("Department cannot be null or empty.");
                _department = value;
            }
        }
        decimal _salary;
        public decimal Salary
        {
            get
            {
                return _salary;
            }
            private set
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
            Console.WriteLine("Annual Salary {0}", CalculateAnnualSalary());
        }

        public decimal CalculateAnnualSalary() 
        { 
            return Salary * 12;
        }

        public void IncreaseSalary(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount cannot be negative.");
            }

            Salary += amount;
        }

        public void DecreaseSalary(decimal amount) 
        {
            if (amount <= 0 || amount > Salary)
            {
                throw new ArgumentException("Amount cannot be negative or greater than Salary");
            }

            Salary -= amount;
        }
    }
}
