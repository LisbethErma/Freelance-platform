using FreelancePlatform.BLL.DTO;
using FreelancePlatform.BLL.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace FreelancePlatform.PL.Views
{
    public partial class CreateEditOrderWindow : Window
    {
        private readonly IOrderService _orderService;
        private readonly int _customerId;
        private readonly int? _orderId;
        private OrderDTO _order;

        public CreateEditOrderWindow(IOrderService orderService, int customerId, int? orderId = null)
        {
            InitializeComponent();
            _orderService = orderService;
            _customerId = customerId;
            _orderId = orderId;

            LoadOrder();
        }

        private void LoadOrder()
        {
            if (_orderId.HasValue)
            {
                _order = _orderService.GetOrderById(_orderId.Value);
                TitleTextBox.Text = _order.Title;
                CategoryComboBox.SelectedItem = CategoryComboBox.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => i.Content.ToString() == _order.Category);
                BudgetTextBox.Text = _order.Budget.ToString();
                DeadlineDatePicker.SelectedDate = _order.Deadline;
                DescriptionTextBox.Text = _order.Description;
            }
            else
            {
                _order = new OrderDTO { CustomerId = _customerId };
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _order.Title = TitleTextBox.Text;
                _order.Category = (CategoryComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
                _order.Budget = decimal.TryParse(BudgetTextBox.Text, out var budget) ? (int)budget : 0;

                _order.Deadline = DeadlineDatePicker.SelectedDate;
                _order.Description = DescriptionTextBox.Text;

                if (_orderId.HasValue)
                    _orderService.UpdateOrder(_order);
                else
                    _orderService.CreateOrder(_order);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
