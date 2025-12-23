// BLL/Services/IFinanceService.cs
using System;

namespace FreelancePlatform.BLL.Services
{
    public interface IFinanceService
    {
        bool TopUpWallet(int userId, decimal amount);
        bool PayForOrder(int orderId, int customerId, int freelancerId, decimal amount);
        bool WithdrawMoney(int userId, decimal amount);
        decimal GetUserBalance(int userId);
        int GetUserBalanceInKopecks(int userId);
    }
}