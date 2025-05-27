using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak.theards
{
    public class EmployeeQueue
    {
        private readonly ConcurrentQueue<Employee> _queue = new();

        public EmployeeQueue(Employee ceo)
        {
            AddEmployee(ceo);
        }

        private void AddEmployee(Employee employee)
        {
            _queue.Enqueue(employee);
            foreach (var subordinate in employee.Subordinates)
            {
                AddEmployee(subordinate);
            }
        }

        public Employee? GetEmployee()
        {
            _queue.TryDequeue(out var emp);
            return emp;
        }

        public bool IsEmpty => _queue.IsEmpty;

        public int Count => _queue.Count;

        public List<Employee> GetAllEmployees()
        {
            var list = new List<Employee>();
            while (!IsEmpty)
            {
                var emp = GetEmployee();
                if (emp != null) list.Add(emp);
            }
            return list;
        }
    }
}
