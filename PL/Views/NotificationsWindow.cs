using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL.Entities;
using FreelancePlatform.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace FreelancePlatform.PL.Views
{
    public partial class NotificationsWindow : Window
    {
        public class NotificationViewModel
        {
            public int Id { get; set; }
            public string Message { get; set; }
            public DateTime CreatedAt { get; set; }
            public bool IsRead { get; set; }
            public int? OrderId { get; set; }

            public bool HasOrder => OrderId.HasValue;

            public Visibility OrderVisibility =>
                HasOrder ? Visibility.Visible : Visibility.Collapsed;
        }

        private readonly IUnitOfWork _unitOfWork;
        private readonly int _userId;

        private readonly ObservableCollection<NotificationViewModel> _notifications =
            new ObservableCollection<NotificationViewModel>();
        private readonly INotificationService _notificationService;
        private readonly int _currentUserId;

        public NotificationsWindow(
            INotificationService notificationService,
            int currentUserId)
        {
            InitializeComponent();

            _notificationService = notificationService;
            _currentUserId = currentUserId;

            LoadNotifications();
        }

        private void LoadNotifications()
        {
            List<Notification> notifications =
                _notificationService.GetUserNotifications(_currentUserId);

            NotificationsListBox.ItemsSource = notifications;
            NotificationsCountText.Text =
                $"Всего уведомлений: {notifications.Count}";
        }

        private int? ParseOrderId(string message)
        {
            var match = Regex.Match(message, @"ID заказа:\s*(\d+)");
            if (match.Success && int.TryParse(match.Groups[1].Value, out int id))
                return id;

            return null;
        }

        private void AcceptButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is FrameworkElement el)) return;
            if (!int.TryParse(el.Tag?.ToString(), out int notificationId)) return;

            var vm = _notifications.FirstOrDefault(n => n.Id == notificationId);
            if (vm == null || !vm.HasOrder) return;

            var order = _unitOfWork.Orders.Get(vm.OrderId.Value);
            if (order == null) return;

            var service = new OrderService(_unitOfWork);
            if (!service.AssignFreelancer(order.Id, _userId)) return;

            MarkAsRead(notificationId);
            LoadNotifications();
        }

        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is FrameworkElement el)) return;
            if (!int.TryParse(el.Tag?.ToString(), out int notificationId)) return;

            MarkAsRead(notificationId);
            LoadNotifications();
        }

        private void MarkAsRead(int notificationId)
        {
            var notif = _unitOfWork.Notifications.Get(notificationId);
            if (notif == null) return;

            notif.IsRead = true;
            _unitOfWork.Save();
        }

        private void ClearAllButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var n in NotificationsListBox.Items)
            {
                ((Notification)n).IsRead = true;
            }

            _notificationService.Save();
            LoadNotifications();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
