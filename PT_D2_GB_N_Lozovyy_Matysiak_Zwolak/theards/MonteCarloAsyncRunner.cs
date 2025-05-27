using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak.theards
{
    public class MonteCarloAsyncRunner
    {
        private const int YEARS = 20;
        private const int SIMULATIONS = 10000;

        public async Task<ResultMonteCarlo> RunAsync(Employee ceo, int concurrencyLevel, IProgress<int>? progress = null)
        {
            var employeeQueue = new EmployeeQueue(ceo);
            var result = new ResultMonteCarlo();
            var allEmployees = employeeQueue.GetAllEmployees();
            int total = allEmployees.Count;
            int processed = 0;

            var batches = allEmployees
                .Select((x, i) => new { Index = i, Value = x })
                .GroupBy(x => x.Index / concurrencyLevel)
                .Select(g => g.Select(x => x.Value).ToList())
                .ToList();

            foreach (var batch in batches)
            {
                var tasks = batch.Select(emp => 
                    Task.Run(() => 
                    {
                        var predictor = new MonteCarloSalaryPrediction(null, result, YEARS, SIMULATIONS);
                        predictor.CalculateForEmployee(emp);
                        Interlocked.Increment(ref processed);
                        progress?.Report(processed * 100 / total);
                    }));

                await Task.WhenAll(tasks);
            }

            return result;
        }
    }
}
