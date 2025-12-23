using FreelancePlatform.DAL.Repositories;
using System;
using System.Collections.Generic;
using FreelancePlatform.DAL.Entities;

public interface INotificationService
{
    void SendNotification(int userId, string message);
    List<Notification> GetUserNotifications(int userId);
    void Save();
}
