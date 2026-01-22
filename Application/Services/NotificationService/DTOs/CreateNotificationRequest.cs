using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.NotificationService.DTOs
{
    public class CreateNotificationRequest
    {
        public int UserId { get; set; }
        public int? OrderId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
    }
}
