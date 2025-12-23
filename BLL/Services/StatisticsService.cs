using FreelancePlatform.BLL.DTO;
using FreelancePlatform.DAL.Repositories;
using System;
using System.Linq;
using System.Collections.Generic;

namespace FreelancePlatform.BLL.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        private const int STATUS_OPEN = 0;
        private const int STATUS_IN_PROGRESS = 1;
        private const int STATUS_COMPLETED = 2;
        private const int STATUS_CANCELLED = 3;

        public StatisticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public FreelancerStatisticsDTO GetFreelancerStatistics(int freelancerId)
        {
            FreelancerStatisticsDTO result = new FreelancerStatisticsDTO
            {
                FreelancerId = freelancerId,
                FreelancerName = "Загрузка...",
                CategoryDistribution = new Dictionary<string, int>(),
                CalculatedFields = new CalculatedStatisticsDTO()
            };

            try
            {
                Console.WriteLine($"=== СТАТИСТИКА ДЛЯ ФРИЛАНСЕРА ID={freelancerId} ===");

                // 1. Получаем фрилансера
                var freelancer = _unitOfWork.Users.Get(freelancerId);
                if (freelancer == null)
                {
                    Console.WriteLine("❌ Фрилансер не найден!");
                    result.FreelancerName = "Фрилансер не найден";
                    
                    return result;
                }

                result.FreelancerName = !string.IsNullOrEmpty(freelancer.FullName)
                    ? freelancer.FullName
                    : freelancer.Username;

                Console.WriteLine($"✅ Фрилансер: {result.FreelancerName}");

                // 2. Получаем ЗАЯВКИ фрилансера (БЕЗ GetApplicationsWithOrders!)
                Console.WriteLine("📋 Получаю заявки...");
                try
                {
                    // ПРОСТОЙ запрос - только заявки, без JOIN с orders
                    var applications = _unitOfWork.Applications
                        .Find(a => a.FreelancerId == freelancerId)
                        .ToList();

                    result.TotalAppliedOrders = applications.Count;
                    result.AcceptedApplications = applications.Count(a =>
                        a.Status != null && a.Status.ToLower() == "accepted");

                    Console.WriteLine($"✅ Заявок: {result.TotalAppliedOrders}, Принято: {result.AcceptedApplications}");

                    // Простой расчет процента принятия
                    if (result.TotalAppliedOrders > 0)
                    {
                        result.ApplicationAcceptanceRate = Math.Round(
                            (decimal)result.AcceptedApplications / result.TotalAppliedOrders * 100,
                            1
                        );
                    }
                }
                catch (Exception appEx)
                {
                    Console.WriteLine($"⚠️ Ошибка при загрузке заявок: {appEx.Message}");
                    // Продолжаем работу, даже если заявки не загрузились
                }

                // 3. Получаем ЗАКАЗЫ фрилансера
                Console.WriteLine("📊 Получаю заказы...");
                try
                {
                    var freelancerOrders = _unitOfWork.Orders
                        .Find(o => o.FreelancerId == freelancerId)
                        .ToList();

                    result.CompletedOrders = freelancerOrders.Count(o => o.Status == STATUS_COMPLETED);
                    result.InProgressOrders = freelancerOrders.Count(o => o.Status == STATUS_IN_PROGRESS);
                    result.TotalEarned = freelancerOrders
                        .Where(o => o.Status == STATUS_COMPLETED)
                        .Sum(o => o.Budget);

                    Console.WriteLine($"✅ Завершено: {result.CompletedOrders}, В работе: {result.InProgressOrders}, Заработано: {result.TotalEarned}");

                    // Популярная категория из заказов
                    result.MostPopularCategory = GetMostPopularCategoryFromOrders(freelancerOrders);

                    // Распределение категорий
                    result.CategoryDistribution = GetCategoryDistributionFromOrders(freelancerOrders);

                    // Расчетные поля
                    if (result.CalculatedFields == null)
                        result.CalculatedFields = new CalculatedStatisticsDTO();

                    result.CalculatedFields.EstimatedMonthlyIncome = CalculateMonthlyIncome(freelancerOrders);
                    result.CalculatedFields.CustomerSatisfactionScore = CalculateSatisfactionScore(freelancerOrders);
                }
                catch (Exception orderEx)
                {
                    Console.WriteLine($"⚠️ Ошибка при загрузке заказов: {orderEx.Message}");
                }

                // 4. Рейтинг из профиля
                result.AverageCustomerRating = (double?)freelancer.Rating ?? 0;
                Console.WriteLine($"⭐ Рейтинг: {result.AverageCustomerRating}");

                // 5. Успешное завершение
                Console.WriteLine($"=== СТАТИСТИКА ЗАГРУЖЕНА УСПЕШНО ===");
               

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌❌❌ КРИТИЧЕСКАЯ ОШИБКА: {ex.Message}");

                result.FreelancerName = "Ошибка загрузки";
               
                return result;
            }
        }

        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ (упрощенные)

        private string GetMostPopularCategoryFromOrders(List<DAL.Entities.Order> orders)
        {
            try
            {
                var categories = orders
                    .Where(o => !string.IsNullOrEmpty(o.Category))
                    .Select(o => o.Category)
                    .ToList();

                if (!categories.Any())
                    return "Нет данных";

                return categories
                    .GroupBy(c => c)
                    .OrderByDescending(g => g.Count())
                    .First()
                    .Key;
            }
            catch
            {
                return "Нет данных";
            }
        }

        private Dictionary<string, int> GetCategoryDistributionFromOrders(List<DAL.Entities.Order> orders)
        {
            try
            {
                return orders
                    .Where(o => !string.IsNullOrEmpty(o.Category))
                    .GroupBy(o => o.Category)
                    .ToDictionary(g => g.Key, g => g.Count());
            }
            catch
            {
                return new Dictionary<string, int>();
            }
        }

        private int CalculateMonthlyIncome(List<DAL.Entities.Order> orders)
        {
            try
            {
                var lastMonth = DateTime.Now.AddMonths(-1);
                return orders
                    .Where(o => o.Status == STATUS_COMPLETED &&
                               o.CompletionDate.HasValue &&
                               o.CompletionDate.Value >= lastMonth)
                    .Sum(o => o.Budget);
            }
            catch
            {
                return 0;
            }
        }

        private double CalculateSatisfactionScore(List<DAL.Entities.Order> orders)
        {
            try
            {
                var ratedOrders = orders
                    .Where(o => o.Status == STATUS_COMPLETED &&
                               o.FreelancerRating.HasValue)
                    .ToList();

                if (!ratedOrders.Any())
                    return 0;

                return Math.Round(ratedOrders.Average(o => o.FreelancerRating.Value), 1);
            }
            catch
            {
                return 0;
            }
        }
    }
}