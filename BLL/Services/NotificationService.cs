using FreelancePlatform.DAL.Entities;

using FreelancePlatform.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;

    public NotificationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public void SendNotification(int userId, string message)
    {
        _unitOfWork.Notifications.Add(new Notification
        {
            UserId = userId,
            Message = message,
            CreatedAt = DateTime.Now,
            IsRead = false
        });

        _unitOfWork.Save();
    }

    public List<Notification> GetUserNotifications(int userId)
    {
        return _unitOfWork.Notifications
            .Find(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToList();
    }

    public void Save()
    {
        _unitOfWork.Save();
    }
}
