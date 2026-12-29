using HireFlow.Common.DTOs;
using System.Collections.Generic;

namespace HireFlow.BLL.Repository.Notification
{
    public interface INotificationService
    {
        List<NotificationReadDTO> GetAllByUserId(string userId);
        int GetUnreadCount(string userId);
        NotificationReadDTO Create(string userId, string message);
        bool MarkAsRead(string userId, int notificationId);
        void MarkAllAsRead(string userId);
    }
}
