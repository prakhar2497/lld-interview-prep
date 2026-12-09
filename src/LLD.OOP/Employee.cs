using System;
using System.Collections.Generic;
using System.Text;

namespace LLD.OOP
{
    public class Employee
    {
        public int employeeId;
        public string name;
        public string department;
        public decimal salary;


        public void DisplayDetails()
        {
            Console.WriteLine("EmployeeId {0}", employeeId);
            Console.WriteLine("Name {0}", name);
            Console.WriteLine("Department {0}", department);
            Console.WriteLine("Monthly Salary {0}", salary);
            Console.WriteLine("Annual Salary {0}", CalculateAnnualSalary(salary));
        }

        public decimal CalculateAnnualSalary(decimal monthlySalary) 
        { 
            return monthlySalary * 12;
        }
    }
}
