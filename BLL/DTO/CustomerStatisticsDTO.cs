using System;
using System.Collections.Generic;

namespace FreelancePlatform.BLL.DTO
{
    public class CustomerStatisticsDTO
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        // Основные метрики
        public int TotalOrdersCreated { get; set; }
        public int OpenOrders { get; set; }
        public int InProgressOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }

        // Финансовые показатели
        public int TotalBudgetAllocated { get; set; }
        public int TotalAmountSpent { get; set; }
        public int AverageOrderBudget { get; set; }

        // Активность
        public int OrdersLastMonth { get; set; }
        public int OrdersLastQuarter { get; set; }
        public DateTime? FirstOrderDate { get; set; }
        public DateTime? LastOrderDate { get; set; }

        // Категории
        public string MostPopularCategory { get; set; }
        public Dictionary<string, int> CategoryDistribution { get; set; }

        // Фрилансеры
        public int UniqueFreelancersHired { get; set; }
        public string MostFrequentFreelancer { get; set; }

        // Рейтинги
        public double AverageOrderRating { get; set; }
        public double AverageFreelancerRating { get; set; }

        // Временные показатели
        public decimal AverageCompletionTimeDays { get; set; }
        public decimal AverageResponseTimeHours { get; set; }

        // Расчетные поля (перенесены из CalculatedStatisticsDTO)
        public double EfficiencyScore { get; set; }
        public decimal BudgetUtilizationPercent { get; set; }

        // Обработка ошибок
        public string ErrorMessage { get; set; }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
    }
}