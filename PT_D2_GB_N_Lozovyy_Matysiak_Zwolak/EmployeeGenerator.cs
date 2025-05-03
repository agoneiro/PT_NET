using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak
{
    public class EmployeeGenerator
    {


        private static readonly List<string> Names = new List<string>
        {
        "Krzysztof", "Michal", "Karol", "Ostap", "Kazimierz",
        "Zofia", "Wojciech", "Miroslawa", "Tadeusz", "Beata",
        "Pawel", "Emilia", "Jerzy"
        };

        public static Employee RandomEmployee(SortingKind sortingKind)
        {
            string randomName = Names[new Random().Next(Names.Count)];
            int randomAge = 25 + new Random().Next(5); 
            double randomSalary = 50000.0 + new Random().Next(1000); 

            return new Employee(randomName, randomAge, randomSalary, Employee.SetWithSortingKind(sortingKind));
        }

        public static Employee GenerateCeoEmployee(SortingKind sortingKind, int subordinatesNumber, int depth)
        {
            Employee ceo = RandomEmployee(sortingKind);

            if (depth == 1)
            {
                return ceo;
            }

            for (int i = 0; i < subordinatesNumber; i++)
            {
                Employee manager = GenerateCeoEmployee(sortingKind, subordinatesNumber, depth - 1);
                ceo.AddSubordinate(manager);
            }

            return ceo;
        }
    }
}
