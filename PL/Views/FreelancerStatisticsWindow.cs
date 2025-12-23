using System;
using System.Windows;
using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL.Repositories;

namespace FreelancePlatform.PL.Views
{
    public partial class FreelancerStatisticsWindow : Window
    {
        private readonly int _freelancerId;
        private readonly IStatisticsService _statisticsService;

        public FreelancerStatisticsWindow(IUnitOfWork unitOfWork, int freelancerId)
        {
            InitializeComponent();

            _freelancerId = freelancerId;
            _statisticsService = new StatisticsService(unitOfWork);

            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                var statistics = _statisticsService.GetFreelancerStatistics(_freelancerId);

                // Общая информация
                FreelancerNameText.Text = $"Фрилансер: {statistics.FreelancerName}";

                // Раздел 1: Общая статистика
                TotalAppliedText.Text = statistics.TotalAppliedOrders.ToString();
                CompletedOrdersText.Text = statistics.CompletedOrders.ToString();
                InProgressText.Text = statistics.InProgressOrders.ToString();
                TotalEarnedText.Text = $"{statistics.TotalEarned:N0} ₽";

                //// Раздел 2: Эффективность
                //SuccessRateText.Text = $"{statistics.SuccessRate}%";
                //SuccessRateProgress.Value = (double)statistics.SuccessRate;
                //ResponseTimeText.Text = statistics.AverageResponseTime.ToString("0.0");
                //LastMonthActivityText.Text = statistics.LastMonthActivity.ToString();

                //// Раздел 3: Время работы
                //TotalWorkHoursText.Text = statistics.TotalWorkHours.ToString("0.0");
                //AverageDurationText.Text = statistics.AverageProjectDuration.ToString("0.0");

                // Раздел 4: Категории и рейтинги
                MostPopularCategoryText.Text = statistics.MostPopularCategory;
                RatingText.Text = statistics.AverageCustomerRating.ToString("0.0");

                // Раздел 5: Расчетные показатели
                if (statistics.CalculatedFields != null)
                {
                    SatisfactionText.Text = statistics.CalculatedFields.CustomerSatisfactionScore.ToString("0.0");
                    MonthlyIncomeText.Text = $"{statistics.CalculatedFields.EstimatedMonthlyIncome:N0} ₽";
                }
                else
                {
                    SatisfactionText.Text = "0.0";
                    MonthlyIncomeText.Text = "0 ₽";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadStatistics();
            MessageBox.Show("Статистика обновлена!",
                "Обновление", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}