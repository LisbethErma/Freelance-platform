using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL;
using FreelancePlatform.DAL.Repositories;
using FreelancePlatform.PL.ViewModels;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FreelancePlatform.PL.Views
{
    public partial class FreelancerMainWindow : Window
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly int _currentUserId;

        private FreelancerOrdersViewModel _viewModel;
        private IApplicationService _applicationService;
        private INotificationService _notificationService;

        public FreelancerMainWindow(int userId)
            : this(new UnitOfWork(new FreelancePlatformDbContext()), userId)
        {
        }

        public FreelancerMainWindow(IUnitOfWork unitOfWork, int userId)
        {
            InitializeComponent();

            _unitOfWork = unitOfWork;
            _currentUserId = userId;

            _notificationService = new NotificationService(_unitOfWork);
            _applicationService = new ApplicationService(_unitOfWork);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var orderService = new OrderService(_unitOfWork);
                _viewModel = new FreelancerOrdersViewModel(orderService, _currentUserId);
                DataContext = _viewModel;

                SearchTextBox.Text = "Поиск по названию или описанию";
                SearchTextBox.Foreground = Brushes.Gray;

                LoadNotifications();
                UpdateNotificationsCount();

                _viewModel.LoadOrdersCommand.Execute(null);
                UpdateOrdersCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // -------------------- УВЕДОМЛЕНИЯ --------------------

        private void NotificationsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new NotificationsWindow(_notificationService, _currentUserId)
            {
                Owner = this
            };

            window.ShowDialog();
            UpdateNotificationsCount();
        }

        private void LoadNotifications()
        {
            var unread = _notificationService
                .GetUserNotifications(_currentUserId)
                .Where(n => !n.IsRead && n.Message.Contains("ПРЕДЛОЖЕНИЕ РАБОТЫ"))
                .ToList();

            if (unread.Any())
            {
                var result = MessageBox.Show(
                    $"У вас {unread.Count} новых предложений.\nОткрыть уведомления?",
                    "Уведомления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information);

                if (result == MessageBoxResult.Yes)
                    NotificationsButton_Click(null, null);
            }
        }

        private void UpdateNotificationsCount()
        {
            int count = _unitOfWork.Notifications
                .Find(n => n.UserId == _currentUserId && !n.IsRead)
                .Count();

            UnreadNotificationsCount.Text = $"{count} непрочитанных";
            UnreadNotificationsCount.Foreground = count > 0 ? Brushes.Red : Brushes.Gray;
            UnreadNotificationsCount.FontWeight = count > 0 ? FontWeights.Bold : FontWeights.Normal;
        }

        // -------------------- ЗАКАЗЫ --------------------

        private void LoadOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.LoadOrdersCommand.Execute(null);
            UpdateOrdersCount();
        }

        private void ApplyToOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int orderId)
            {
                _applicationService.ApplyToOrder(orderId, _currentUserId, null, null);
                MessageBox.Show("Вы откликнулись на заказ", "Успех");
            }
        }

        private void UpdateOrdersCount()
        {
            OrdersCountText.Text = $"Найдено: {_viewModel.OrdersCount} заказов";
        }

        // -------------------- ПОИСК И ФИЛЬТРЫ --------------------

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrdersCount();
        }

        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "Поиск по названию или описанию";
            SearchTextBox.Foreground = Brushes.Gray;
            MinBudgetTextBox.Text = "";
            MaxBudgetTextBox.Text = "";
            CategoryComboBox.SelectedItem = null;

            _viewModel.ResetFilters();
            UpdateOrdersCount();
        }

        private void BudgetTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender == MinBudgetTextBox)
                _viewModel.MinBudgetText = MinBudgetTextBox.Text;
            else if (sender == MaxBudgetTextBox)
                _viewModel.MaxBudgetText = MaxBudgetTextBox.Text;
        }

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text.StartsWith("Поиск"))
            {
                SearchTextBox.Text = "";
                SearchTextBox.Foreground = Brushes.Black;
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                SearchTextBox.Text = "Поиск по названию или описанию";
                SearchTextBox.Foreground = Brushes.Gray;
                _viewModel.SearchText = "";
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (SearchTextBox.IsFocused)
                _viewModel.SearchText = SearchTextBox.Text;
        }

        // -------------------- НАВИГАЦИЯ --------------------

        private void OpenMyApplicationsButton_Click(object sender, RoutedEventArgs e)
        {
            new MyApplicationsWindow(_unitOfWork, _currentUserId) { Owner = this }.ShowDialog();
        }

        private void OpenStatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            new FreelancerStatisticsWindow(
                new UnitOfWork(new FreelancePlatformDbContext()),
                _currentUserId)
            { Owner = this }.ShowDialog();
        }

        private void WithdrawButton_Click(object sender, RoutedEventArgs e)
        {
            new WithdrawMoneyWindow(
                new UnitOfWork(new FreelancePlatformDbContext()),
                _currentUserId)
            { Owner = this }.ShowDialog();
        }

        private void OpenProfileButton_Click(object sender, RoutedEventArgs e)
        {
            new FreelancerProfileWindow(
                new UnitOfWork(new FreelancePlatformDbContext()),
                _currentUserId)
            { Owner = this }.ShowDialog();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }
    }
}
