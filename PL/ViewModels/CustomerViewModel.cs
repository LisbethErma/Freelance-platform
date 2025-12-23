using FreelancePlatform.BLL.DTO;
using FreelancePlatform.BLL.Services;
using FreelancePlatform.BLL.ViewModels;
using System.Collections.ObjectModel;
using System.Windows;

namespace FreelancePlatform.PL.ViewModels
{
    public class CustomerViewModel : ObservableObject
    {
        private readonly IOrderService _orderService;
        private readonly int _userId;

        private ObservableCollection<OrderDTO> _orders;
        private string _statusMessage;
        private OrderDTO _selectedOrder;

        public ObservableCollection<OrderDTO> Orders
        {
            get => _orders;
            set => SetProperty(ref _orders, value);
        }

        public OrderDTO SelectedOrder
        {
            get => _selectedOrder;
            set => SetProperty(ref _selectedOrder, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public CustomerViewModel(IOrderService orderService, int userId)
        {
            _orderService = orderService;
            _userId = userId;

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var orders = _orderService.GetUserOrders(_userId);
                Orders = new ObservableCollection<OrderDTO>(orders);
                StatusMessage = $"Загружено заказов: {Orders.Count}";
            }
            catch (System.Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
            }
        }

        public void DeleteSelectedOrder()
        {
            if (SelectedOrder == null)
            {
                StatusMessage = "Выберите заказ";
                return;
            }

            _orderService.DeleteOrder(SelectedOrder.Id);
            Orders.Remove(SelectedOrder);
            StatusMessage = "Заказ удалён";
        }
    }
}
