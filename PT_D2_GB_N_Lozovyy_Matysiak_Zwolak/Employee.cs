using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Xml.Serialization;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak
{  
    [Serializable]
    public class Employee : IComparable<Employee> 
    {
        private static int _nextId = 0;

        [XmlIgnore]
        public int Id { get; set;  }
        
        public string Name { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }
        
        [XmlArray("Subordinates")]
        [XmlArrayItem("Employee")]
        public ObservableCollection<Employee> Subordinates { get; set; }
        
        [XmlIgnore]
        public ContextMenu ContextMenu { get; set; }
        public EmployeeMetrics Metric { get; set; }
       
        public Employee(string name, int age, double salary, ICollection<Employee>? subordinates = null, EmployeeMetrics? metric = null)
        {
            Name = name;
            Age = age;
            Salary = salary;
            Subordinates = new ObservableCollection<Employee>();
            Id = _nextId++;
            ContextMenu = new ContextMenu();
            Metric = metric ?? new EmployeeMetrics();
        }

        public Employee()
        {
            Name = "";
            Age = 0;
            Salary = 0;
            Subordinates = new ObservableCollection<Employee>();
            ContextMenu = new ContextMenu();
            Metric = new EmployeeMetrics();
            Id = _nextId++;
        }

        public void AddSubordinate(Employee subordinate)
        {
            Subordinates.Add(subordinate);
        }

        private int CountAllSubordinates()
        {
            int count = Subordinates.Count;
            foreach (var emp in Subordinates)
            {
                count += emp.CountAllSubordinates();
            }
            return count;
        }
        
        public override bool Equals(object? obj)
        {
            if (obj is not Employee other) return false;
            return Name == other.Name &&
                   Age == other.Age &&
                   Salary.Equals(other.Salary) &&
                   Id == other.Id &&
                   Subordinates.OrderBy(e => e.Id).SequenceEqual(other.Subordinates.OrderBy(e => e.Id));
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Name?.GetHashCode() ?? 0;
            hash = hash * 31 + Age;
            hash = hash * 31 + Salary.GetHashCode();
            hash = hash * 31 + Subordinates?.GetHashCode() ?? 0;
            hash = hash * 31 + Id;
            return hash;
        }

        public int CompareTo(Employee? other)
        {
            if (other == null) return 1;
            int result = string.Compare(Name, other.Name, StringComparison.Ordinal);
            if (result != 0) return result;

            result = Salary.CompareTo(other.Salary);
            if (result != 0) return result;

            result = Age.CompareTo(other.Age);
            if (result != 0) return result;

            return Id.CompareTo(other.Id);
        }

        public override string ToString()
        {
            return ToStringRecursive(0);
        }

        private string ToStringRecursive(int depth)
        {
            var sb = new StringBuilder();
            sb.Append(new string('\t', depth));
            sb.AppendLine($"Employee Id={Id}, Name={Name}, Age={Age}, Salary={Salary}");

            foreach (var sub in Subordinates)
            {
                sb.Append(sub.ToStringRecursive(depth + 1));
            }

            return sb.ToString();
        }
    }
}
