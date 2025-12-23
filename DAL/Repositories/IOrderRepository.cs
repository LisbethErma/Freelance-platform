using FreelancePlatform.DAL.Entities;
using System.Collections.Generic;

namespace FreelancePlatform.DAL.Repositories
{
    public interface IOrderRepository : IRepository<Order>
    {
        // Основные методы для заказов
        void Add(Order order);
        void Update(Order order);
        void Delete(int orderId);
        Order GetNoTracking(int id);

        // Получение заказов по разным критериям
        IEnumerable<Order> GetOpenOrders();
        IEnumerable<Order> GetUserOrders(int userId);
        IEnumerable<Order> GetFilteredOrders(string category, int? minBudget, int? maxBudget, string search);
        IEnumerable<Order> GetAllOrdersWithUsers();
        IEnumerable<Order> GetOrdersByCustomerId(int customerId);

        // Управление статусами
        void ChangeStatus(int orderId, int status);

        // Дополнительные методы (опционально, можно добавить в интерфейс)
        IEnumerable<Order> GetOrdersByStatus(int status);
        IEnumerable<Order> GetOrdersByCategory(string category);
        int GetCustomerOrderCount(int customerId);
    }
}