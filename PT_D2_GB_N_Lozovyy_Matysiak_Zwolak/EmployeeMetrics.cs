using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak
{
    public enum Team
    {
        SoftwareDevelopment,
        AIDevelopment,
        QualityAssurance,
        DevOps,
        UXDesign,
        DataScience,
        ProductManagement,
        HumanResources,
        Marketing,
        CustomerSupport


    }
    public class EmployeeMetrics { 
       public int Rating { get; set; } // 1 - 10
       public Team Team { get; set; }
        public double PerformanceScore { get; set; }
        public EmployeeMetrics(int rating, Team team, double performanceScore = 0)
        {
            Rating = rating;
            Team = team;
            PerformanceScore = performanceScore;
        }
        public EmployeeMetrics() { }


    }
}
