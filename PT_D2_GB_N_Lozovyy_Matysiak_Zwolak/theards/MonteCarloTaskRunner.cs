using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak.theards
{
    public class MonteCarloTaskRunner
    {
        private const int YEARS = 20;
        private const int SIMULATIONS = 10000;

        public async Task<ResultMonteCarlo> RunAsync(Employee ceo, int threadCount, IProgress<int>? progress = null)
        {
            var employeeQueue = new EmployeeQueue(ceo);
            var result = new ResultMonteCarlo();
            var tasks = new List<Task>();
            int total = employeeQueue.Count;
            int processed = 0;
            object locker = new();

            for (int i = 0; i < threadCount; i++)
            {
                tasks.Add(Task.Run(() =>
                {
                    var predictor = new MonteCarloSalaryPrediction(employeeQueue, result, YEARS, SIMULATIONS);

                    while (!employeeQueue.IsEmpty)
                    {
                        var emp = employeeQueue.GetEmployee();
                        if (emp == null) continue;

                        predictor.CalculateForEmployee(emp); 

                        lock (locker)
                        {
                            processed++;
                            progress?.Report(processed * 100 / total);
                        }
                    }
                }));
            }

            await Task.WhenAll(tasks);
            return result;
        }

    }
}
