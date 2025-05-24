using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak.theards
{
    public class MonteCarloSalaryPrediction
    {
        private readonly EmployeeQueue employeeQueue;
        private readonly ResultMonteCarlo resultMonteCarlo;
        private readonly int years;
        private readonly int simulations;

        public MonteCarloSalaryPrediction(EmployeeQueue queue, ResultMonteCarlo result, int years, int simulations)
        {
            employeeQueue = queue;
            resultMonteCarlo = result;
            this.years = years;
            this.simulations = simulations;
        }

        public void CalculateForEmployee(Employee employee)
        {
            var rand = new Random();
            var finalSalaries = new double[simulations];

            for (int i = 0; i < simulations; i++)
            {
                double salary = employee.Salary;
                for (int y = 0; y < years; y++)
                {
                    salary *= (1 + rand.NextDouble() * 0.1 - 0.05);
                }
                finalSalaries[i] = salary;
            }

            var avgSalary = CalculateAverage(finalSalaries);
            resultMonteCarlo.AddResult(employee, avgSalary);
        }

        private double CalculateAverage(double[] data)
        {
            double sum = 0;
            foreach (var val in data)
                sum += val;
            return sum / data.Length;
        }
    }
}
