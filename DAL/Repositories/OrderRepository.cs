using FreelancePlatform.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace FreelancePlatform.DAL.Repositories
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        private readonly FreelancePlatformDbContext _context;

        public OrderRepository(FreelancePlatformDbContext context) : base(context)
        {
            _context = context;
        }

        // ====== ПЕРЕОПРЕДЕЛЯЕМ Get для Order ======
        public override Order Get(int id)
        {
            try
            {
                Console.WriteLine($"🔍 OrderRepository.Get() для orderId={id}");

                // Используем прямой SQL запрос вместо _dbSet.Find()
                return _context.Database.SqlQuery<Order>(
                    @"SELECT 
                    id, title, description, budget, deadline, category, status,
                    customerid, freelancerid, createddate, startdate, completiondate,
                    customerrating, freelancerrating
                  FROM public.orders 
                  WHERE id = @p0",
                    id
                ).FirstOrDefault();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка в OrderRepository.Get: {ex.Message}");
                return null;
            }
        }

        // ====== ОСНОВНЫЕ CRUD МЕТОДЫ ======

        public void Add(Order order)
        {
            _context.Orders.Add(order);
        }

        public void Update(Order order)
        {
            _context.Entry(order).State = EntityState.Modified;
        }

        public void Delete(int orderId)
        {
            // Получаем сущность через DbSet.Find() — она всегда отслеживается
            var order = _dbSet.Find(orderId);

            if (order != null)
            {
                _dbSet.Remove(order); // безопасно, объект отслеживается
            }
        }


        // ====== СПЕЦИАЛЬНЫЕ МЕТОДЫ ДЛЯ ЗАКАЗОВ ======

        public IEnumerable<Order> GetOpenOrders()
        {
            try
            {
                // Используем безопасный SQL запрос
                return _context.Database.SqlQuery<Order>(
                    @"SELECT 
                    id, title, description, budget, deadline, category, status,
                    customerid, freelancerid, createddate, startdate, completiondate,
                    customerrating, freelancerrating
                  FROM public.orders 
                  WHERE status = 0
                  ORDER BY createddate DESC"
                ).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка в GetOpenOrders: {ex.Message}");
                return new List<Order>();
            }
        }

        public IEnumerable<Order> GetUserOrders(int userId)
        {
            try
            {
                // Получаем заказы, где пользователь является заказчиком ИЛИ фрилансером
                return _context.Database.SqlQuery<Order>(
                    @"SELECT 
                    id, title, description, budget, deadline, category, status,
                    customerid, freelancerid, createddate, startdate, completiondate,
                    customerrating, freelancerrating
                  FROM public.orders 
                  WHERE customerid = @p0 OR freelancerid = @p0
                  ORDER BY createddate DESC",
                    userId
                ).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка в GetUserOrders: {ex.Message}");
                return new List<Order>();
            }
        }

        public IEnumerable<Order> GetFilteredOrders(string category, int? minBudget, int? maxBudget, string search)
        {
            try
            {
                // Строим базовый запрос
                string sql = @"SELECT 
                    id, title, description, budget, deadline, category, status,
                    customerid, freelancerid, createddate, startdate, completiondate,
                    customerrating, freelancerrating
                  FROM public.orders 
                  WHERE status = 0"; // Только открытые заказы

                var parameters = new List<object>();

                // Добавляем фильтр по категории
                if (!string.IsNullOrEmpty(category))
                {
                    sql += " AND category LIKE @p" + parameters.Count;
                    parameters.Add("%" + category + "%");
                }

                // Добавляем фильтр по минимальному бюджету
                if (minBudget.HasValue)
                {
                    sql += " AND budget >= @p" + parameters.Count;
                    parameters.Add(minBudget.Value * 100); // Конвертируем в копейки
                }

                // Добавляем фильтр по максимальному бюджету
                if (maxBudget.HasValue)
                {
                    sql += " AND budget <= @p" + parameters.Count;
                    parameters.Add(maxBudget.Value * 100); // Конвертируем в копейки
                }

                // Добавляем поиск по тексту
                if (!string.IsNullOrEmpty(search))
                {
                    sql += " AND (title LIKE @p" + parameters.Count +
                           " OR description LIKE @p" + parameters.Count + ")";
                    parameters.Add("%" + search + "%");
                }

                sql += " ORDER BY createddate DESC";

                return _context.Database.SqlQuery<Order>(sql, parameters.ToArray()).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка в GetFilteredOrders: {ex.Message}");
                return new List<Order>();
            }
        }

        public IEnumerable<Order> GetAllOrdersWithUsers()
        {
            try
            {
                // Получаем все заказы с основной информацией
                return _context.Database.SqlQuery<Order>(
                    @"SELECT 
                    id, title, description, budget, deadline, category, status,
                    customerid, freelancerid, createddate, startdate, completiondate,
                    customerrating, freelancerrating
                  FROM public.orders 
                  ORDER BY createddate DESC"
                ).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка в GetAllOrdersWithUsers: {ex.Message}");
                return new List<Order>();
            }
        }

        public void ChangeStatus(int orderId, int status)
        {
            try
            {
                var order = Get(orderId); // Используем наш переопределенный Get
                if (order != null)
                {
                    order.Status = status;

                    // Устанавливаем даты в зависимости от статуса
                    if (status == 1) // В работе
                    {
                        order.StartDate = DateTime.Now;
                    }
                    else if (status == 2) // Завершен
                    {
                        order.CompletionDate = DateTime.Now;
                    }

                    // Используем прямой SQL для обновления
                    _context.Database.ExecuteSqlCommand(
                        @"UPDATE public.orders 
                      SET status = @p0, startdate = @p1, completiondate = @p2 
                      WHERE id = @p3",
                        status,
                        order.StartDate,
                        order.CompletionDate,
                        orderId
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка в ChangeStatus: {ex.Message}");
                throw;
            }
        }

        // ====== МЕТОД ДЛЯ ЗАКАЗЧИКА ======

        public IEnumerable<Order> GetOrdersByCustomerId(int customerId)
        {
            try
            {
                return _context.Database.SqlQuery<Order>(
                    @"SELECT 
                    id, title, description, budget, deadline, category, status,
                    customerid, freelancerid, createddate, startdate, completiondate,
                    customerrating, freelancerrating
                  FROM public.orders 
                  WHERE customerid = @p0
                  ORDER BY createddate DESC",
                    customerId
                ).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка в GetOrdersByCustomerId: {ex.Message}");
                return new List<Order>();
            }
        }

        // ====== ДОПОЛНИТЕЛЬНЫЕ ПОЛЕЗНЫЕ МЕТОДЫ ======

        public IEnumerable<Order> GetOrdersByStatus(int status)
        {
            try
            {
                return _context.Database.SqlQuery<Order>(
                    @"SELECT 
                    id, title, description, budget, deadline, category, status,
                    customerid, freelancerid, createddate, startdate, completiondate,
                    customerrating, freelancerrating
                  FROM public.orders 
                  WHERE status = @p0
                  ORDER BY createddate DESC",
                    status
                ).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка в GetOrdersByStatus: {ex.Message}");
                return new List<Order>();
            }
        }

        public IEnumerable<Order> GetOrdersByCategory(string category)
        {
            try
            {
                return _context.Database.SqlQuery<Order>(
                    @"SELECT 
                    id, title, description, budget, deadline, category, status,
                    customerid, freelancerid, createddate, startdate, completiondate,
                    customerrating, freelancerrating
                  FROM public.orders 
                  WHERE category = @p0 AND status = 0
                  ORDER BY createddate DESC",
                    category
                ).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка в GetOrdersByCategory: {ex.Message}");
                return new List<Order>();
            }
        }
        public Order GetNoTracking(int id)
        {
            try
            {
                Console.WriteLine($"?? OrderRepository.GetNoTracking() для orderId={id}");

                var order = _context.Orders
                    .AsNoTracking() // Важно: БЕЗ отслеживания изменений
                    .FirstOrDefault(o => o.Id == id);

                return order;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в GetNoTracking: {ex.Message}");
                throw;
            }
        }
        public int GetCustomerOrderCount(int customerId)
        {
            try
            {
                var count = _context.Database.SqlQuery<int>(
                    "SELECT COUNT(*) FROM public.orders WHERE customerid = @p0",
                    customerId
                ).FirstOrDefault();

                return count;
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Ошибка в GetCustomerOrderCount: {ex.Message}");
                return 0;
            }
        }
    }
}