using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericsC_2
{
    internal class Employee:IComparable<Employee>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public Employee(int _Id,string _Name,decimal _Salary)
        {
            Id = _Id;
            Name = _Name;
            Salary = _Salary;
        }
        public override string ToString()
        {
            return $"Id:{Id}\n,Name is :{Name}\n,Salary is :{Salary}";
        }
        public override bool Equals(object? obj)
        {
            Employee? employee = obj as Employee;
            if (employee is null)
            {
                return false;
                
            }
            return this.Id == employee.Id && this.Name == employee.Name && this.Salary == employee.Salary;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id,Name,Salary);
        }

        public int CompareTo(Employee? other)
        {
            if(other is null)
            {
                return 1;
            }
            return Id.CompareTo(other.Id);
        }
    }
}
