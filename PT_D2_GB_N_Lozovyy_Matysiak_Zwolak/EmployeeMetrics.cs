using System;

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
    
    public class EmployeeMetrics : IComparable<EmployeeMetrics>     
    { 
        public int Rating { get; set; } // 1 - 10
        public Team Team { get; set; }
        public double PerformanceScore { get; set; }
        
        public EmployeeMetrics(int rating, Team team, double performanceScore = 0)
        {
            Rating = rating;
            Team = team;
            PerformanceScore = performanceScore;
        }

        public EmployeeMetrics()
        {
            
        }
        
        public int CompareTo(EmployeeMetrics? other)
        {
            if (other == null) return 1;

            int result = Rating.CompareTo(other.Rating);
            if (result != 0) return result;
            
            return PerformanceScore.CompareTo(other.PerformanceScore);
        }
    }
}
