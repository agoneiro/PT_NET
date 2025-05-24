using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak.theards
{
    public class ResultMonteCarlo
    {
        private readonly ConcurrentDictionary<Employee, double> _results = new();
        private readonly ConcurrentDictionary<Employee, long> _processingTimes = new();

        public void AddResult(Employee emp, double predictedSalary)
        {
            _results[emp] = predictedSalary;
        }

        public double GetPredictedSalary(Employee emp)
        {
            return _results.TryGetValue(emp, out var value) ? value : double.NaN;
        }

        public void AddProcessingTime(Employee emp, long duration)
        {
            _processingTimes[emp] = duration;
        }

        public long GetProcessingTime(Employee emp)
        {
            return _processingTimes.TryGetValue(emp, out var time) ? time : -1L;
        }

        public Dictionary<Employee, double> GetResults()
        {
            return new Dictionary<Employee, double>(_results);
        }

        public Dictionary<Employee, long> GetProcessingTimes()
        {
            return new Dictionary<Employee, long>(_processingTimes);
        }

        public int Count => _results.Count;
    }
}
