using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ChatService.DTOs
{
    public class SendChatMessageRequest
    {
        public string Message { get; set; }
        public int RecieverId { get; set; }
        public int? ChatId { get; set; }
    }
}
