using FreelancePlatform.BLL.DTO;
using System.Collections.Generic;

namespace FreelancePlatform.BLL.Services
{
    public interface IOrderService
    {
        // Метод для получения категорий
        IEnumerable<string> GetOrderCategories();

        // Существующие методы
        IEnumerable<OrderDTO> GetOpenOrders();
        IEnumerable<OrderDTO> GetUserOrders(int userId);
        IEnumerable<OrderDTO> GetFilteredOrders(string category, int? minBudget, int? maxBudget, string search);
        IEnumerable<OrderDTO> GetAllOrders();
        OrderDTO GetOrderById(int id);
        void CreateOrder(OrderDTO orderDto);
        void UpdateOrder(OrderDTO orderDto);
        void DeleteOrder(int orderId);
        bool AssignFreelancer(int orderId, int freelancerId);
        void ChangeOrderStatus(int orderId, int status);
    }
}