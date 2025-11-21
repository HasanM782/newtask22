using System;
using System.Collections.Generic;
using System.Text;

namespace enumstructertasks.EmployeeList
{
    internal class Employee
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime Birthday { get; set; }
        public double Salary { get; set; }

        public Employee(string name, string surname, DateTime birthday, double salary)
        {
            Name = name;
            Surname = surname;
            Birthday = birthday;
            Salary = salary;
        }
    }
}