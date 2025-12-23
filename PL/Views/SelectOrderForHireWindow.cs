using FreelancePlatform.BLL.DTO;
using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace FreelancePlatform.PL.Views
{
    public partial class SelectOrderForHireWindow : Window
    {
        public class SelectableOrderDTO
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public decimal Budget { get; set; }
            public DateTime? Deadline { get; set; }
            public string Category { get; set; }
            public string Status { get; set; }
            public int CustomerId { get; set; }
            public bool IsSelected { get; set; }
        }

        private readonly IUnitOfWork _unitOfWork;
        private readonly int _customerId;
        private readonly int _freelancerId;
        private readonly ObservableCollection<SelectableOrderDTO> _orders;

        public List<int> SelectedOrderIds => _orders
            .Where(o => o.IsSelected)
            .Select(o => o.Id)
            .ToList();

        public SelectOrderForHireWindow(IUnitOfWork unitOfWork, int customerId, int freelancerId)
        {
            InitializeComponent();
            _unitOfWork = unitOfWork;
            _customerId = customerId;
            _freelancerId = freelancerId;
            _orders = new ObservableCollection<SelectableOrderDTO>();

            LoadCustomerOrders();
            UpdateSelectionInfo();
        }

        private void LoadCustomerOrders()
        {
            try
            {
                // Получаем открытые заказы текущего заказчика
                var orderService = new OrderService(_unitOfWork);
                var orders = orderService.GetUserOrders(_customerId)
                    .Where(o => o.Status == "Open" && o.FreelancerId == null)
                    .ToList();

                _orders.Clear();
                foreach (var order in orders)
                {
                    _orders.Add(new SelectableOrderDTO
                    {
                        Id = order.Id,
                        Title = order.Title,
                        Description = order.Description,
                        Budget = order.Budget / 100m, // Конвертируем из копеек
                        Deadline = order.Deadline,
                        Category = order.Category,
                        Status = order.Status,
                        CustomerId = order.CustomerId,
                        IsSelected = false
                    });
                }

                OrdersItemsControl.ItemsSource = _orders;

                if (_orders.Count == 0)
                {
                    SelectionInfoText.Text = "У вас нет открытых заказов для найма";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateSelectionInfo()
        {
            int selectedCount = SelectedOrderIds.Count;
            SelectionInfoText.Text = selectedCount > 0
                ? $"Выбрано заказов: {selectedCount}"
                : "Выберите один или несколько заказов";
        }

        private void CheckBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            UpdateSelectionInfo();
        }

        private void HireButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedIds = SelectedOrderIds;

            if (selectedIds.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один заказ для найма",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы собираетесь нанять фрилансера на {selectedIds.Count} заказ(ов).\n" +
                "Отправить приглашение фрилансеру?",
                "Подтверждение найма",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                DialogResult = true;
                Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}