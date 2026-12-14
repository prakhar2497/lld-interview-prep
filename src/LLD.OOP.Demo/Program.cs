using LLD.OOP;

Console.WriteLine("Hello, World!");
Employee e1 = new Employee(1, "Employee-1", "Finance", 50000);
e1.DisplayDetails();
e1.IncreaseSalary(10000);
e1.DisplayDetails();
e1.DecreaseSalary(20000);
e1.DisplayDetails();