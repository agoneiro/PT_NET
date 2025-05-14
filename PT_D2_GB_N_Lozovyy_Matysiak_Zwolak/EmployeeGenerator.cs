using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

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
        
        public static Employee RandomEmployee()
        {
            string randomName = Names[new Random().Next(Names.Count)];
            int randomAge = 25 + new Random().Next(5); 
            double randomSalary = 50000.0 + new Random().Next(1000); 

            return new Employee(randomName, randomAge, randomSalary,null,RandomEmployeeMetrics());
        }
        
        public static EmployeeMetrics RandomEmployeeMetrics()
        {   
            Random rnd = new Random();
            int rating = rnd.Next(1,11);
            Array teams = Enum.GetValues(typeof(Team));
            double perf = rnd.NextDouble();

            int idx = rnd.Next(teams.Length);
            Team team = (Team)teams.GetValue(idx);
            return new EmployeeMetrics(rating, team, perf);
        }
        
        public static Employee GenerateCeoEmployee(int subordinatesNumber, int depth)
        {
            Employee ceo = RandomEmployee();

            if (depth == 1)
            {
                return ceo;
            }

            for (int i = 0; i < subordinatesNumber; i++)
            {
                Employee manager = GenerateCeoEmployee(subordinatesNumber, depth - 1);
                ceo.AddSubordinate(manager);
            }

            return ceo;
        }

        
        public static bool RemoveEmployeeById(Employee parent, int idToRemove)
        {
            // Szukamy pracownika do usunięcia w bezpośrednich podwładnych
            foreach (var emp in parent.Subordinates)
            {
                if (emp.Id == idToRemove)
                {
                    parent.Subordinates.Remove(emp);
                    Debug.WriteLine($"Usunięto pracownika: {emp.Name}, {emp.Id}");
                    return true;
                }
            }

            // Jeśli nie znaleziono, przeszukujemy rekurencyjnie podwładnych
            foreach (var sub in parent.Subordinates.ToList())
            {
                if (RemoveEmployeeById(sub, idToRemove))
                    return true;
            }

            return false;
        }

    }
}
