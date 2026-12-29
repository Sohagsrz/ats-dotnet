using AutoMapper;
using HireFlow.Common.DTOs;
using HireFlow.DAL.EF;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HireFlow.BLL.Repository.Notification
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext dbContext;
        private readonly IMapper mapper;

        public NotificationService(AppDbContext dbContext, IMapper mapper)
        {
            this.dbContext = dbContext;
            this.mapper = mapper;
        }

        public List<NotificationReadDTO> GetAllByUserId(string userId)
        {
            var data = this.dbContext.Notifications
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            return this.mapper.Map<List<NotificationReadDTO>>(data);
        }

        public int GetUnreadCount(string userId)
        {
            return this.dbContext.Notifications
                .Count(x => x.UserId == userId && !x.IsRead);
        }

        public NotificationReadDTO Create(string userId, string message)
        {
            var entity = new HireFlow.DAL.EF.Models.Notification
            {
                UserId = userId,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            this.dbContext.Notifications.Add(entity);
            this.dbContext.SaveChanges();

            return this.mapper.Map<NotificationReadDTO>(entity);
        }

        public bool MarkAsRead(string userId, int notificationId)
        {
            var data = this.dbContext.Notifications
                .FirstOrDefault(x => x.Id == notificationId && x.UserId == userId);

            if (data == null)
                return false;

            if (!data.IsRead)
            {
                data.IsRead = true;
                this.dbContext.SaveChanges();
            }

            return true;
        }

        public void MarkAllAsRead(string userId)
        {
            var unread = this.dbContext.Notifications
                .Where(x => x.UserId == userId && !x.IsRead)
                .ToList();

            if (unread.Count == 0)
                return;

            foreach (var item in unread)
            {
                item.IsRead = true;
            }

            this.dbContext.SaveChanges();
        }
    }
}
