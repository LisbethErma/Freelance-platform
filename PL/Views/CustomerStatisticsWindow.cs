using FreelancePlatform.BLL.DTO;
using FreelancePlatform.BLL.Services;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FreelancePlatform.PL.Views
{
    public partial class CustomerStatisticsWindow : Window
    {
        private readonly ICustomerStatisticsService _statisticsService;
        private readonly int _customerId;
        private CustomerStatisticsDTO _statistics;

        public CustomerStatisticsWindow(int customerId, ICustomerStatisticsService statisticsService)
        {
            InitializeComponent();
            _customerId = customerId;
            _statisticsService = statisticsService;
            Loaded += CustomerStatisticsWindow_Loaded;
        }

        private void CustomerStatisticsWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                LoadingPanel.Visibility = Visibility.Visible;
                ContentPanel.Visibility = Visibility.Collapsed;
                ErrorPanel.Visibility = Visibility.Collapsed;

                _statistics = _statisticsService.GetCustomerStatistics(_customerId);

                if (_statistics.HasError)
                {
                    ShowError(_statistics.ErrorMessage);
                    return;
                }

                DisplayStatistics();

                LoadingPanel.Visibility = Visibility.Collapsed;
                ContentPanel.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void DisplayStatistics()
        {
            // Основная информация
            CustomerNameText.Text = _statistics.CustomerName;

            // Карточки с основными метриками
            TotalOrdersCard.Text = _statistics.TotalOrdersCreated.ToString();
            CompletedOrdersCard.Text = _statistics.CompletedOrders.ToString();
            TotalSpentCard.Text = $"{_statistics.TotalAmountSpent:N0} ₽";
            AvgBudgetCard.Text = $"{_statistics.AverageOrderBudget:N0} ₽";

            // Статусы заказов
            OpenOrdersProgress.Value = CalculatePercentage(_statistics.OpenOrders, _statistics.TotalOrdersCreated);
            InProgressOrdersProgress.Value = CalculatePercentage(_statistics.InProgressOrders, _statistics.TotalOrdersCreated);
            CompletedOrdersProgress.Value = CalculatePercentage(_statistics.CompletedOrders, _statistics.TotalOrdersCreated);
            CancelledOrdersProgress.Value = CalculatePercentage(_statistics.CancelledOrders, _statistics.TotalOrdersCreated);

            // Текстовые метки
            OpenOrdersText.Text = $"{_statistics.OpenOrders} ({OpenOrdersProgress.Value:F1}%)";
            InProgressOrdersText.Text = $"{_statistics.InProgressOrders} ({InProgressOrdersProgress.Value:F1}%)";
            CompletedOrdersText.Text = $"{_statistics.CompletedOrders} ({CompletedOrdersProgress.Value:F1}%)";
            CancelledOrdersText.Text = $"{_statistics.CancelledOrders} ({CancelledOrdersProgress.Value:F1}%)";

            // Активность
            LastMonthText.Text = _statistics.OrdersLastMonth.ToString();
            LastQuarterText.Text = _statistics.OrdersLastQuarter.ToString();
            FirstOrderText.Text = _statistics.FirstOrderDate?.ToString("dd.MM.yyyy") ?? "Нет данных";
            LastOrderText.Text = _statistics.LastOrderDate?.ToString("dd.MM.yyyy") ?? "Нет данных";

            // Категории
            PopularCategoryText.Text = _statistics.MostPopularCategory;

            // Фрилансеры
            UniqueFreelancersText.Text = _statistics.UniqueFreelancersHired.ToString();
            FrequentFreelancerText.Text = _statistics.MostFrequentFreelancer;

            // Рейтинги
            OrderRatingText.Text = _statistics.AverageOrderRating.ToString("F1");
            FreelancerRatingText.Text = _statistics.AverageFreelancerRating.ToString("F1");

            // Время
            AvgCompletionTimeText.Text = $"{_statistics.AverageCompletionTimeDays:F1} дней";
            AvgResponseTimeText.Text = $"{_statistics.AverageResponseTimeHours:F1} часов";

            // Расчетные показатели
            EfficiencyScoreText.Text = _statistics.EfficiencyScore.ToString("F1");
            BudgetUtilizationText.Text = $"{_statistics.BudgetUtilizationPercent:F1}%";

            // Заполняем распределение категорий
            FillCategoryDistribution();
        }

        private double CalculatePercentage(int part, int total)
        {
            if (total == 0) return 0;
            return Math.Round((double)part / total * 100, 1);
        }

        private void FillCategoryDistribution()
        {
            CategoryDistributionPanel.Children.Clear();

            if (_statistics.CategoryDistribution == null || _statistics.CategoryDistribution.Count == 0)
            {
                CategoryDistributionPanel.Children.Add(new TextBlock
                {
                    Text = "Нет данных по категориям",
                    Foreground = Brushes.Gray,
                    FontStyle = FontStyles.Italic
                });
                return;
            }

            foreach (var category in _statistics.CategoryDistribution)
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };

                row.Children.Add(new TextBlock
                {
                    Text = category.Key,
                    Width = 120,
                    TextTrimming = TextTrimming.CharacterEllipsis
                });

                row.Children.Add(new ProgressBar
                {
                    Value = CalculatePercentage(category.Value, _statistics.TotalOrdersCreated),
                    Width = 150,
                    Height = 8,
                    Margin = new Thickness(10, 0, 10, 0)
                });

                row.Children.Add(new TextBlock
                {
                    Text = $"{category.Value} ({CalculatePercentage(category.Value, _statistics.TotalOrdersCreated):F1}%)",
                    MinWidth = 60
                });

                CategoryDistributionPanel.Children.Add(row);
            }
        }

        private void ShowError(string message)
        {
            LoadingPanel.Visibility = Visibility.Collapsed;
            ContentPanel.Visibility = Visibility.Collapsed;
            ErrorPanel.Visibility = Visibility.Visible;
            ErrorText.Text = message;
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadStatistics();
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = $"Статистика_заказчика_{_customerId}_{DateTime.Now:yyyyMMdd}",
                    Filter = "CSV файл (*.csv)|*.csv"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    var reportBytes = _statisticsService.GenerateStatisticsReport(
                        _customerId,
                        ReportFormat.CSV
                    );

                    System.IO.File.WriteAllBytes(saveDialog.FileName, reportBytes);

                    MessageBox.Show("Отчет успешно экспортирован!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}