using FreelancePlatform.BLL.DTO;
using FreelancePlatform.DAL;
using FreelancePlatform.DAL.Entities;
using FreelancePlatform.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FreelancePlatform.BLL.Services
{
    public class CustomerStatisticsService : ICustomerStatisticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerStatisticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public CustomerStatisticsDTO GetCustomerStatistics(int customerId)
        {
            var result = new CustomerStatisticsDTO
            {
                CustomerId = customerId,
                CustomerName = "Загрузка...",
                CategoryDistribution = new Dictionary<string, int>()
            };

            try
            {
                Console.WriteLine($"=== СТАТИСТИКА ДЛЯ ЗАКАЗЧИКА ID={customerId} ===");

                // 1. Получаем заказчика
                var customer = _unitOfWork.Users.Get(customerId);
                if (customer == null)
                {
                    Console.WriteLine("❌ Заказчик не найден!");
                    result.CustomerName = "Заказчик не найден";
                    result.ErrorMessage = "Пользователь не найден в системе";
                    return result;
                }

                result.CustomerName = !string.IsNullOrEmpty(customer.FullName)
                    ? customer.FullName
                    : customer.Username;

                Console.WriteLine($"✅ Заказчик: {result.CustomerName}");

                // 2. ИСПОЛЬЗУЙТЕ ПРЯМОЙ SQL ВМЕСТО ЛЮБЫХ РЕПОЗИТОРИЕВ
                Console.WriteLine("📋 Получаю заказы заказчика через прямой SQL...");

                List<Order> allCustomerOrders;
                using (var context = new FreelancePlatformDbContext())
                {
                    allCustomerOrders = context.Database.SqlQuery<Order>(
                        @"SELECT 
                        id, title, description, budget, deadline, category, status,
                        customerid, freelancerid, createddate, startdate, completiondate,
                        customerrating, freelancerrating
                      FROM public.orders 
                      WHERE customerid = @p0",
                        customerId
                    ).ToList();
                }

                Console.WriteLine($"✅ Найдено заказов: {allCustomerOrders.Count}");

                if (!allCustomerOrders.Any())
                {
                    Console.WriteLine("ℹ️ У заказчика нет заказов");
                    SetDefaultStatistics(result);
                    return result;
                }

                // 3. Рассчитываем статистику
                CalculateStatistics(result, allCustomerOrders);

                Console.WriteLine($"✅ Статистика успешно рассчитана");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"🔥 Критическая ошибка в GetCustomerStatistics: {ex.Message}");
                Console.WriteLine($"🔥 StackTrace: {ex.StackTrace}");

                result.ErrorMessage = $"Ошибка получения статистики: {ex.Message}";
            }

            return result;
        }

        // Реализация метода GenerateStatisticsReport
        public byte[] GenerateStatisticsReport(int customerId, ReportFormat format)
        {
            if (format != ReportFormat.CSV)
                throw new NotSupportedException("Пока поддерживается только CSV");

            var s = GetCustomerStatistics(customerId);
            if (s.HasError)
                throw new InvalidOperationException(s.ErrorMessage);

            var lines = new List<string>
    {
        "Показатель;Значение",
        $"Заказчик;{s.CustomerName}",
        $"Всего заказов;{s.TotalOrdersCreated}",
        $"Открытые;{s.OpenOrders}",
        $"В работе;{s.InProgressOrders}",
        $"Завершенные;{s.CompletedOrders}",
        $"Отмененные;{s.CancelledOrders}",
        $"Потрачено;{s.TotalAmountSpent}",
        $"Средний бюджет;{s.AverageOrderBudget}",
        $"За последний месяц;{s.OrdersLastMonth}",
        $"За последний квартал;{s.OrdersLastQuarter}",
        $"Средний рейтинг заказов;{s.AverageOrderRating:F1}",
        $"Средний рейтинг фрилансеров;{s.AverageFreelancerRating:F1}",
        $"Эффективность;{s.EfficiencyScore:F1}",
        $"Использование бюджета;{s.BudgetUtilizationPercent:F1}%"
    };

            lines.Add("");
            lines.Add("Категория;Количество");

            foreach (var c in s.CategoryDistribution)
                lines.Add($"{c.Key};{c.Value}");

            return System.Text.Encoding.UTF8.GetBytes(string.Join("\n", lines));
        }


        private void SetDefaultStatistics(CustomerStatisticsDTO result)
        {
            result.TotalOrdersCreated = 0;
            result.CompletedOrders = 0;
            result.OpenOrders = 0;
            result.InProgressOrders = 0;
            result.CancelledOrders = 0;
            result.TotalAmountSpent = 0;
            result.TotalBudgetAllocated = 0;
            result.AverageOrderBudget = 0;
            result.OrdersLastMonth = 0;
            result.OrdersLastQuarter = 0;
            result.UniqueFreelancersHired = 0;
            result.MostPopularCategory = "Нет данных";
            result.FirstOrderDate = null;
            result.LastOrderDate = null;
            result.AverageOrderRating = 0;
            result.AverageFreelancerRating = 0;
            result.AverageCompletionTimeDays = 0;
            result.AverageResponseTimeHours = 0;
            result.EfficiencyScore = 0;
            result.BudgetUtilizationPercent = 0;
            result.MostFrequentFreelancer = "Нет данных";
        }

        private void CalculateStatistics(CustomerStatisticsDTO result, List<Order> orders)
        {
            result.TotalOrdersCreated = orders.Count;
            result.CompletedOrders = orders.Count(o => o.Status == 2); // Completed
            result.OpenOrders = orders.Count(o => o.Status == 0); // Open
            result.InProgressOrders = orders.Count(o => o.Status == 1); // InProgress
            result.CancelledOrders = orders.Count(o => o.Status == 3); // Cancelled

            // Финансы
            var completedOrders = orders.Where(o => o.Status == 2).ToList();
            result.TotalAmountSpent = completedOrders.Sum(o => o.Budget);
            result.TotalBudgetAllocated = orders.Sum(o => o.Budget);
            result.AverageOrderBudget = orders.Any() ? (int)orders.Average(o => o.Budget) : 0;

            // Распределение по категориям
            result.CategoryDistribution = orders
                .GroupBy(o => o.Category)
                .ToDictionary(g => g.Key, g => g.Count());

            result.MostPopularCategory = result.CategoryDistribution.Any()
                ? result.CategoryDistribution.OrderByDescending(kv => kv.Value).First().Key
                : "Нет данных";

            // Фрилансеры
            var freelancerOrders = orders.Where(o => o.FreelancerId.HasValue).ToList();
            result.UniqueFreelancersHired = freelancerOrders
                .Select(o => o.FreelancerId.Value)
                .Distinct()
                .Count();

            // Самый частый фрилансер
            var mostFrequentFreelancer = freelancerOrders
                .GroupBy(o => o.FreelancerId)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            result.MostFrequentFreelancer = mostFrequentFreelancer != null
                ? $"Фрилансер ID: {mostFrequentFreelancer.Key}" // Можно позже добавить имя
                : "Нет данных";

            // Даты
            var orderedOrders = orders.OrderBy(o => o.CreatedDate).ToList();
            if (orderedOrders.Any())
            {
                result.FirstOrderDate = orderedOrders.First().CreatedDate;
                result.LastOrderDate = orderedOrders.Last().CreatedDate;
            }

            // Активность
            var monthAgo = DateTime.Now.AddMonths(-1);
            var quarterAgo = DateTime.Now.AddMonths(-3);

            result.OrdersLastMonth = orders.Count(o => o.CreatedDate >= monthAgo);
            result.OrdersLastQuarter = orders.Count(o => o.CreatedDate >= quarterAgo);

            // Рейтинги
            var ordersWithCustomerRating = orders.Where(o => o.CustomerRating.HasValue).ToList();
            result.AverageOrderRating = ordersWithCustomerRating.Any()
                ? ordersWithCustomerRating.Average(o => o.CustomerRating.Value)
                : 0;

            var ordersWithFreelancerRating = orders.Where(o => o.FreelancerRating.HasValue).ToList();
            result.AverageFreelancerRating = ordersWithFreelancerRating.Any()
                ? ordersWithFreelancerRating.Average(o => o.FreelancerRating.Value)
                : 0;

            // Время выполнения (только завершенные заказы с датами)
            var completedWithDates = completedOrders
                .Where(o => o.StartDate.HasValue && o.CompletionDate.HasValue)
                .ToList();

            if (completedWithDates.Any())
            {
                result.AverageCompletionTimeDays = (decimal)completedWithDates
                    .Average(o => (o.CompletionDate.Value - o.StartDate.Value).TotalDays);
            }

            // Эффективность (упрощенная формула)
            if (result.TotalOrdersCreated > 0)
            {
                var completionRate = (double)result.CompletedOrders / result.TotalOrdersCreated * 100;
                var ratingScore = (result.AverageOrderRating + result.AverageFreelancerRating) / 2 * 10;
                result.EfficiencyScore = completionRate * 0.6 + ratingScore * 0.4;

                // Использование бюджета
                if (result.TotalBudgetAllocated > 0)
                {
                    result.BudgetUtilizationPercent = (decimal)result.TotalAmountSpent / result.TotalBudgetAllocated * 100;
                }
            }
        }
    }
}