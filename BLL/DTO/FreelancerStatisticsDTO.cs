using System.Collections.Generic;

namespace FreelancePlatform.BLL.DTO
{
    public class FreelancerStatisticsDTO
    {
        public int FreelancerId { get; set; }
        public string FreelancerName { get; set; }
        public int TotalAppliedOrders { get; set; }
        public int AcceptedApplications { get; set; }
        public int CompletedOrders { get; set; }
        public int InProgressOrders { get; set; }
        public int TotalEarned { get; set; } // Изменено на int (копейки)
        public double AverageCustomerRating { get; set; } // Изменено на double
        public int LastMonthActivity { get; set; }
        public decimal ApplicationAcceptanceRate { get; set; }
        public string MostPopularCategory { get; set; }
        public Dictionary<string, int> CategoryDistribution { get; set; }
        public CalculatedStatisticsDTO CalculatedFields { get; set; }
    }

    public class CalculatedStatisticsDTO
    {
        public decimal AverageResponseTime { get; set; }
        public int EstimatedMonthlyIncome { get; set; } // Изменено на int
        public double CustomerSatisfactionScore { get; set; } // Изменено на double
    }
}