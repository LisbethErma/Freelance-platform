using FreelancePlatform.DAL.Repositories;
using System;
using System.Windows;

namespace FreelancePlatform.PL.Views
{
    public partial class OrderDetailsWindow : Window
    {
        public OrderDetailsWindow(IUnitOfWork unitOfWork, int orderId)
        {
            InitializeComponent();
            LoadOrderDetails(unitOfWork, orderId);
        }

        private void LoadOrderDetails(IUnitOfWork unitOfWork, int orderId)
        {
            try
            {
                var order = unitOfWork.Orders.Get(orderId);
                if (order == null)
                {
                    MessageBox.Show("Заказ не найден", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                // Заполняем данные
                TitleText.Text = order.Title;
                DescriptionText.Text = order.Description;
                BudgetText.Text = $"{(order.Budget / 100m):N0} ₽";
                DeadlineText.Text = order.Deadline?.ToString("dd.MM.yyyy") ?? "Не указан";
                CategoryText.Text = order.Category ?? "Не указана";
                StatusText.Text = GetStatusText(order.Status);
                OrderIdText.Text = order.Id.ToString();
                CreatedAtText.Text = order.CreatedDate?.ToString("dd.MM.yyyy") ?? "Не указана";

                // Информация о заказчике
                var customer = unitOfWork.Users.Get(order.CustomerId);
                CustomerText.Text = customer != null
                    ? $"{customer.FullName} ({customer.Email})"
                    : "Неизвестный заказчик";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных заказа: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetStatusText(int status)
        {
            return status switch
            {
                0 => "Открыт",
                1 => "В работе",
                2 => "Завершен",
                3 => "Отменен",
                _ => "Неизвестен"
            };
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}