using Application.Generic_DTOs;
using Application.Services.ChatService.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ChatService
{
    public interface IChatService
    {
        Task SendChatMessage(SendChatMessageRequest request);
        //  Task<List<GetChatResponse>> GetUserChats();
       Task<PaginationResponse<GetChatResponse>> GetUserChats(
  PaginationRequest request);
        Task<PaginationResponse<GetChatMessageResponse>> GetMessagesByChatId(int chatId, PaginationRequest request);
        Task UpdateMessageIsRead(int messageId);
    }
}
