using FreelancePlatform.BLL.DTO;
using FreelancePlatform.BLL.Services;
using FreelancePlatform.DAL.Repositories;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FreelancePlatform.PL.Views
{
    public partial class CustomerOrdersWindow : Window
    {
        private readonly IOrderService _orderService;
        private readonly int _customerId;
        private ObservableCollection<OrderDTO> _orders;

        public CustomerOrdersWindow(IOrderService orderService, int customerId)
        {
            InitializeComponent();
            _orderService = orderService;
            _customerId = customerId;

            LoadOrders();
        }

        private void LoadOrders()
        {
            _orders = new ObservableCollection<OrderDTO>(_orderService.GetUserOrders(_customerId));
            OrdersItemsControl.ItemsSource = _orders;
            OrdersCountText.Text = $"Всего заказов: {_orders.Count}";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void CreateOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new CreateEditOrderWindow(_orderService, _customerId);
            if (window.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void EditOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int orderId)
            {
                var window = new CreateEditOrderWindow(_orderService, _customerId, orderId);
                if (window.ShowDialog() == true)
                {
                    LoadOrders();
                }
            }
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int orderId)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить этот заказ?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    _orderService.DeleteOrder(orderId);
                    LoadOrders();
                }
            }
        }
    }
}