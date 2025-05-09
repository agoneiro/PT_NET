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
        public EmployeeMetrics(int rating, Team team) {
            Rating = rating;
            Team = team;
        }
        public EmployeeMetrics() { }


    }
}
