using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak.theards
{
    public class MonteCarloDelegateRunner
    {
        private const int YEARS = 20;
        private const int SIMULATIONS = 10000;

        public delegate void MonteCarloDelegate();

        public Task<ResultMonteCarlo> RunAsync(Employee ceo, int threadCount, IProgress<int>? progress = null)
        {
            var tcs = new TaskCompletionSource<ResultMonteCarlo>();

            Thread thread = new(() =>
            {
                try
                {
                    var employeeQueue = new EmployeeQueue(ceo);
                    var result = new ResultMonteCarlo();
                    int total = employeeQueue.Count;
                    int processed = 0;
                    object locker = new();

                    var threads = new List<Thread>();
                    int completedThreads = 0;
                    ManualResetEvent resetEvent = new(false);

                    for (int i = 0; i < threadCount; i++)
                    {
                        MonteCarloDelegate del = () =>
                        {
                            var predictor = new MonteCarloSalaryPrediction(employeeQueue, result, YEARS, SIMULATIONS);

                            while (true)
                            {
                                Employee? emp;

                                lock (locker)
                                {
                                    if (employeeQueue.IsEmpty) break;
                                    emp = employeeQueue.GetEmployee();
                                }

                                if (emp == null) continue;

                                predictor.CalculateForEmployee(emp);

                                lock (locker)
                                {
                                    processed++;
                                    progress?.Report(processed * 100 / total);
                                }
                            }

                            lock (locker)
                            {
                                completedThreads++;
                                if (completedThreads == threadCount)
                                    resetEvent.Set();
                            }
                        };

                        var workerThread = new Thread(new ThreadStart(del));
                        threads.Add(workerThread);
                        workerThread.Start();
                    }

                    resetEvent.WaitOne();
                    tcs.SetResult(result);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });

            thread.Start();
            return tcs.Task;
        }
    }
}
