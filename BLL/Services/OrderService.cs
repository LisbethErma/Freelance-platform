using FreelancePlatform.BLL.DTO;
using FreelancePlatform.DAL.Entities;
using FreelancePlatform.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace FreelancePlatform.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        // Создаем константы для статусов
        public const int STATUS_OPEN = 0;
        public const int STATUS_IN_PROGRESS = 1;
        public const int STATUS_COMPLETED = 2;
        public const int STATUS_CANCELLED = 3;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Получение уникальных категорий из базы данных
        public IEnumerable<string> GetOrderCategories()
        {
            try
            {
                Console.WriteLine("=== НАЧАЛО GetOrderCategories ===");

                if (_unitOfWork == null || _unitOfWork.Orders == null)
                {
                    Console.WriteLine("ERROR: _unitOfWork или _unitOfWork.Orders is NULL!");
                    return new List<string>();
                }

                // Получаем все заказы
                var orders = _unitOfWork.Orders.GetAll();

                // Извлекаем уникальные категории
                var categories = orders
                    .Where(o => !string.IsNullOrWhiteSpace(o.Category))
                    .Select(o => o.Category.Trim())
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();

                Console.WriteLine($"Получено {categories.Count} уникальных категорий из БД");
                Console.WriteLine("=== КОНЕЦ GetOrderCategories ===");

                return categories;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!!! ОШИБКА в GetOrderCategories !!!");
                Console.WriteLine($"Сообщение: {ex.Message}");

                // Возвращаем пустой список в случае ошибки
                return new List<string>();
            }
        }

        // Получение уникальных категорий из открытых заказов (альтернативный вариант)
        public IEnumerable<string> GetOpenOrderCategories()
        {
            try
            {
                Console.WriteLine("=== НАЧАЛО GetOpenOrderCategories ===");

                var openOrders = GetOpenOrders();

                var categories = openOrders
                    .Where(o => !string.IsNullOrWhiteSpace(o.Category))
                    .Select(o => o.Category.Trim())
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();

                Console.WriteLine($"Получено {categories.Count} уникальных категорий из открытых заказов");
                Console.WriteLine("=== КОНЕЦ GetOpenOrderCategories ===");

                return categories;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!!! ОШИБКА в GetOpenOrderCategories !!!");
                Console.WriteLine($"Сообщение: {ex.Message}");
                return new List<string>();
            }
        }

        public IEnumerable<OrderDTO> GetOpenOrders()
        {
            try
            {
                Console.WriteLine("=== НАЧАЛО GetOpenOrders ===");

                if (_unitOfWork == null || _unitOfWork.Orders == null)
                {
                    Console.WriteLine("ERROR: _unitOfWork или _unitOfWork.Orders is NULL!");
                    return new List<OrderDTO>();
                }

                Console.WriteLine("UnitOfWork и Orders доступны");
                Console.WriteLine("Пытаюсь вызвать GetOpenOrders() из репозитория...");

                var orders = _unitOfWork.Orders.GetOpenOrders();
                Console.WriteLine($"Получено {orders?.Count() ?? 0} заказов");

                if (orders == null || !orders.Any())
                {
                    Console.WriteLine("WARNING: Заказов нет или список пуст!");
                    return new List<OrderDTO>();
                }

                Console.WriteLine("Преобразую в DTO...");
                var result = orders.Select(MapToDTO).ToList();

                Console.WriteLine($"Успешно создано {result.Count} DTO");
                Console.WriteLine("=== КОНЕЦ GetOpenOrders ===");

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!!! КРИТИЧЕСКАЯ ОШИБКА в GetOpenOrders !!!");
                Console.WriteLine($"Сообщение: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Внутренняя ошибка: {ex.InnerException.Message}");
                }

                MessageBox.Show($"Детальная ошибка загрузки:\n{ex.Message}\n\nПроверьте подключение к БД",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                return new List<OrderDTO>();
            }
        }

        public IEnumerable<OrderDTO> GetUserOrders(int userId)
        {
            var orders = _unitOfWork.Orders.GetUserOrders(userId);
            return orders.Select(MapToDTO);
        }

        public IEnumerable<OrderDTO> GetFilteredOrders(string category, int? minBudget, int? maxBudget, string search)
        {
            var orders = _unitOfWork.Orders.GetFilteredOrders(category, minBudget, maxBudget, search);
            return orders.Select(MapToDTO);
        }

        public IEnumerable<OrderDTO> GetAllOrders()
        {
            var orders = _unitOfWork.Orders.GetAllOrdersWithUsers();
            return orders.Select(MapToDTO);
        }

        public OrderDTO GetOrderById(int id)
        {
            var order = _unitOfWork.Orders.Get(id);
            return order == null ? null : MapToDTO(order);
        }

        public void CreateOrder(OrderDTO orderDto)
        {
            var order = new Order
            {
                Title = orderDto.Title,
                Description = orderDto.Description,
                Budget = orderDto.Budget,
                Deadline = orderDto.Deadline,
                Category = orderDto.Category,
                Status = STATUS_OPEN,
                CustomerId = orderDto.CustomerId,
                CreatedDate = DateTime.Now,
                CustomerRating = (int?)orderDto.CustomerRating, // ИСПРАВЛЕНО: приведение типа
                FreelancerRating = (int?)orderDto.FreelancerRating // ИСПРАВЛЕНО: приведение типа
            };

            _unitOfWork.Orders.Add(order);
            _unitOfWork.Save();
        }

        public void UpdateOrder(OrderDTO orderDto)
        {
            var order = _unitOfWork.Orders.Get(orderDto.Id);
            if (order == null) return;

            order.Title = orderDto.Title;
            order.Description = orderDto.Description;
            order.Budget = orderDto.Budget;
            order.Deadline = orderDto.Deadline;
            order.Category = orderDto.Category;
            order.CustomerRating = (int?)orderDto.CustomerRating; // ИСПРАВЛЕНО: приведение типа
            order.FreelancerRating = (int?)orderDto.FreelancerRating; // ИСПРАВЛЕНО: приведение типа

            _unitOfWork.Orders.Update(order);
            _unitOfWork.Save();
        }

        public void DeleteOrder(int orderId)
        {
            _unitOfWork.Orders.Delete(orderId);
            _unitOfWork.Save();
        }

        public bool AssignFreelancer(int orderId, int freelancerId)
        {
            var order = _unitOfWork.Orders.Get(orderId);
            if (order == null || order.Status != STATUS_OPEN)
                return false;

            var freelancer = _unitOfWork.Users.Get(freelancerId);
            if (freelancer == null)
                return false;

            // Обновляем заказ
            order.FreelancerId = freelancerId;
            order.Status = STATUS_IN_PROGRESS; // В работе
            order.StartDate = DateTime.Now;

            _unitOfWork.Orders.Update(order);
            _unitOfWork.Save();

            // Создаем уведомление для заказчика
            var notificationService = new NotificationService(_unitOfWork);
            string message = $"Фрилансер {freelancer.FullName} принял ваш заказ \"{order.Title}\". " +
                             $"Заказ переведен в статус 'В работе'.";
            notificationService.SendNotification(order.CustomerId, message);

            return true;
        }

        public void ChangeOrderStatus(int orderId, int status)
        {
            var order = _unitOfWork.Orders.Get(orderId);
            if (order != null)
            {
                order.Status = status;
                _unitOfWork.Orders.Update(order);
                _unitOfWork.Save();
            }
        }

        private OrderDTO MapToDTO(Order order)
        {
            string customerName = "Неизвестный заказчик";
            if (order.Customer != null)
            {
                customerName = !string.IsNullOrEmpty(order.Customer.FullName)
                    ? order.Customer.FullName
                    : order.Customer.Username;
            }

            // Получение имени фрилансера
            string freelancerName = null;
            if (order.FreelancerId.HasValue)
            {
                var freelancer = _unitOfWork.Users.Get(order.FreelancerId.Value);
                if (freelancer != null)
                {
                    freelancerName = !string.IsNullOrEmpty(freelancer.FullName)
                        ? freelancer.FullName
                        : freelancer.Username;
                }
            }

            string statusString = GetStatusString(order.Status);

            return new OrderDTO
            {
                Id = order.Id,
                Title = order.Title,
                Description = order.Description,
                Budget = order.Budget,
                Deadline = order.Deadline,
                Category = order.Category,
                Status = statusString,
                CustomerId = order.CustomerId,
                CustomerName = customerName,
                FreelancerId = order.FreelancerId,
                FreelancerName = freelancerName,
                CreatedAt = order.CreatedDate,
                StartedAt = order.StartDate,
                CompletedAt = order.CompletionDate,
                CustomerRating = (decimal?)order.CustomerRating, // ИСПРАВЛЕНО: приведение типа
                FreelancerRating = (decimal?)order.FreelancerRating // ИСПРАВЛЕНО: приведение типа
            };
        }

        private string GetStatusString(int status)
        {
            return status switch
            {
                STATUS_OPEN => "Open",
                STATUS_IN_PROGRESS => "In Progress",
                STATUS_COMPLETED => "Completed",
                STATUS_CANCELLED => "Cancelled",
                _ => "Unknown"
            };
        }
    }
}