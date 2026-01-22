using Application.Generic_DTOs;
using Application.Services.NotificationService.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.NotificationService
{
    public interface INotificationService
    {
        Task CreateNotification(CreateNotificationRequest request);
        Task UpdateIsReaded(int notificationId);
        Task UpdateAllIsReaded();
        Task<PaginationResponse<GetNotificationResponse>> GetUserNotifications(PaginationRequest request);
    }
}
