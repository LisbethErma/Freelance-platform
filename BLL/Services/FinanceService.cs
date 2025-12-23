// BLL/Services/FinanceService.cs
using FreelancePlatform.DAL.Repositories;
using System;
using System.Data.Entity;
using System.Linq;

namespace FreelancePlatform.BLL.Services
{
    public class FinanceService : IFinanceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FinanceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public bool WithdrawMoney(int userId, decimal amount)
        {
            try
            {
               

                // 1. Валидация
                if (amount <= 0)
                {
                    Console.WriteLine("❌ Ошибка: сумма должна быть больше 0");
                    return false;
                }

                if (amount < 100)
                {
                    Console.WriteLine("❌ Ошибка: минимальная сумма вывода 100 руб.");
                    return false;
                }

                // 2. Получаем пользователя
                Console.WriteLine($"🔍 Поиск пользователя в БД...");
                var user = _unitOfWork.Users.Get(userId);

                if (user == null)
                {
                    Console.WriteLine($"❌ Ошибка: пользователь с ID {userId} не найден в БД");
                    return false;
                }

                Console.WriteLine($"✅ Пользователь найден: {user.Username}");

                // 3. Конвертируем в копейки
                int amountInKopecks = (int)(amount * 100);
                Console.WriteLine($"💵 Сумма в копейках: {amountInKopecks} коп.");

                // 4. Проверяем баланс
                Console.WriteLine($"📊 Баланс пользователя: {user.Balance} коп. ({user.Balance / 100m:N2} руб.)");

                if (user.Balance < amountInKopecks)
                {
                    Console.WriteLine($"❌ Недостаточно средств!");
                    Console.WriteLine($"   Нужно: {amountInKopecks} коп.");
                    Console.WriteLine($"   Есть: {user.Balance} коп.");
                    Console.WriteLine($"   Не хватает: {amountInKopecks - user.Balance} коп.");
                    return false;
                }

                // 5. Начинаем транзакцию
                Console.WriteLine($"🔄 Начало транзакции...");
                _unitOfWork.BeginTransaction();

                try
                {
                    // 6. Списываем средства
                    int oldBalance = user.Balance;
                    user.Balance -= amountInKopecks;
                    _unitOfWork.Users.Update(user);
                    _unitOfWork.Save();

                    // 7. Обновляем пользователя
                    Console.WriteLine($"📝 Обновление пользователя в БД...");
                    _unitOfWork.Users.Update(user);

                    // 8. Создаем транзакцию
                    var transaction = new DAL.Entities.Transaction
                    {
                        UserId = userId,
                        Type = "Вывод средств",
                        Amount = -amountInKopecks,
                        Description = $"Вывод средств: {amount:N2} руб.",
                        CreatedAt = DateTime.Now,
                        OrderId = null
                    };

                    _unitOfWork.Transactions.Add(transaction);
                    Console.WriteLine($"📋 Запись транзакции создана");

                    // 9. Сохраняем изменения
                   
                    int changes = _unitOfWork.Save();
                   

                    // 10. Коммитим транзакцию
                    _unitOfWork.CommitTransaction();


                    return true;
                }
                catch (Exception ex)
                {
                    // Откатываем при ошибке
                    Console.WriteLine($"❌ ОШИБКА В ТРАНЗАКЦИИ:");
                    Console.WriteLine($"   Сообщение: {ex.Message}");

                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"   Внутренняя ошибка: {ex.InnerException.Message}");
                    }

                    _unitOfWork.RollbackTransaction();
                    Console.WriteLine($"🔄 Транзакция откатана");

                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 КРИТИЧЕСКАЯ ОШИБКА WithdrawMoney:");
                Console.WriteLine($"   Сообщение: {ex.Message}");
                Console.WriteLine($"   StackTrace: {ex.StackTrace}");
                return false;
            }
        }

        public bool TopUpWallet(int userId, decimal amount)
        {
            try
            {
                Console.WriteLine($"=== ПОПОЛНЕНИЕ БАЛАНСА ===");

                if (amount <= 0)
                    return false;

                var user = _unitOfWork.Users.Get(userId);
                if (user == null)
                    return false;

                int amountInKopecks = (int)(amount * 100);

                _unitOfWork.BeginTransaction();

                try
                {
                    user.Balance += amountInKopecks;
                    _unitOfWork.Users.Update(user);

                    var transaction = new DAL.Entities.Transaction
                    {
                        UserId = userId,
                        Type = "Пополнение",
                        Amount = amountInKopecks,
                        Description = $"Пополнение баланса на {amount} руб.",
                        CreatedAt = DateTime.Now
                    };
                    _unitOfWork.Transactions.Add(transaction);

                    _unitOfWork.Save();
                    _unitOfWork.CommitTransaction();

                    Console.WriteLine($"Баланс пополнен. Новый баланс: {user.Balance / 100m} руб.");
                    return true;
                }
                catch (Exception)
                {
                    _unitOfWork.RollbackTransaction();
                    throw;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка TopUpWallet: {ex.Message}");
                return false;
            }
        }

        public bool PayForOrder(int orderId, int customerId, int freelancerId, decimal amount)
        {
            // Существующий код остается без изменений
            // ... ваш текущий код PayForOrder ...

            return true; // Замените на реальную реализацию
        }

        public decimal GetUserBalance(int userId)
        {
            try
            {
                var user = _unitOfWork.Users.Get(userId);
                if (user == null)
                    return 0;

                decimal balance = user.Balance / 100m;
                Console.WriteLine($"Запрос баланса пользователя {userId}: {balance} руб.");
                return balance;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка GetUserBalance: {ex.Message}");
                return 0;
            }
        }

        public int GetUserBalanceInKopecks(int userId)
        {
            try
            {
                var user = _unitOfWork.Users.Get(userId);
                if (user == null)
                    return 0;

                Console.WriteLine($"Запрос баланса в копейках пользователя {userId}: {user.Balance} коп.");
                return user.Balance;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка GetUserBalanceInKopecks: {ex.Message}");
                return 0;
            }
        }
    }
}