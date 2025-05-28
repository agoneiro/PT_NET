using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak.theards
{
    public class MonteCarloBackgroundWorker
    {
        private const int YEARS = 20;
        private const int SIMULATIONS = 10000;

        private Employee ceo;
        private int threadCount;
        private IProgress<int>? progress;
        private ResultMonteCarlo result;
        
        private BackgroundWorker _backgroundWorker;
        private TaskCompletionSource<ResultMonteCarlo>? _tcs;
        public event Action<ResultMonteCarlo>? OnFinished;

        public MonteCarloBackgroundWorker()
        {
            _backgroundWorker = new BackgroundWorker();
            _backgroundWorker.DoWork += DoWork;
            _backgroundWorker.RunWorkerCompleted += RunWorkerCompleted;
        }

        public Task<ResultMonteCarlo> RunAsync(Employee ceo, int threadCount, IProgress<int>? progress = null)
        {
            if (_backgroundWorker.IsBusy)
                throw new InvalidOperationException("BackgroundWorker is busy");
            
            this.ceo = ceo;
            this.threadCount = threadCount;
            this.progress = progress;

            _tcs = new TaskCompletionSource<ResultMonteCarlo>();
            _backgroundWorker.RunWorkerAsync();

            return _tcs.Task;
        }

        private void DoWork(object? sender, DoWorkEventArgs e)
        {
            var employeeQueue = new EmployeeQueue(ceo);
            result = new ResultMonteCarlo();
            int total = employeeQueue.Count;
            int processed = 0;
            object locker = new();

            List<Thread> threads = new();

            for (int i = 0; i < threadCount; i++)
            {
                var thread = new Thread(() =>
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
                });

                threads.Add(thread);
                thread.Start();
            }

            foreach (var thread in threads)
                thread.Join();

            e.Result = result;
        }

        private void RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Result is ResultMonteCarlo result)
            {
                _tcs?.SetResult(result);
                OnFinished?.Invoke(result);
            }
            else if (e.Error != null)
            {
                _tcs?.SetException(e.Error);
            }
            else
            {
                _tcs?.SetCanceled();
            }
        }

    }
}
