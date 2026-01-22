using Application.Generic_DTOs;
using Application.Repositories;
using Application.Services.ChatService.DTOs;
using Application.Services.CurrentUserService;
using Application.Services.Service.DTOs;
using Domin.Entittes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ChatService
{
    public class ChatService : IChatService
    {
        private readonly IGenericRepository<Chat> _chatRepo;
        private readonly IGenericRepository<ChatMessage> _chatMessageRepo;
        private readonly ICurrentUserService _currentUserService;
        public ChatService(IGenericRepository<Chat> chatRepo, IGenericRepository<ChatMessage> chatMessageRepo, ICurrentUserService currentUserService)
        {
            _chatRepo = chatRepo;
            _chatMessageRepo = chatMessageRepo;
            _currentUserService = currentUserService;
        }

        public async Task SendChatMessage(SendChatMessageRequest request)
        {
            var userId = _currentUserService.UserId.Value;
            var chat = new Chat();

            if (request.ChatId == null)
            {
                chat = new Chat
                {
                    FirstUserId = userId,
                    SecondUserId = request.RecieverId,
                    LastMessageDate = DateTime.UtcNow,
                };

                await _chatRepo.InsertAsync(chat);
                await _chatRepo.SaveChangesAsync();
            }
            else
            {
                chat = await _chatRepo.GetByIdAsync(request.ChatId.Value);
                chat.LastMessageDate = DateTime.UtcNow;

                _chatRepo.Update(chat);
                await _chatRepo.SaveChangesAsync();
            }

            var message = new ChatMessage
            {
                ChatId = chat.Id,
                SenderId = userId,
                ReciverId = request.RecieverId,
                IsRead = false,
                CreatedDate = DateTime.UtcNow,
                Message = request.Message,
            };

            await _chatMessageRepo.InsertAsync(message);
            await _chatMessageRepo.SaveChangesAsync();
        }

        // public async Task<List<GetChatResponse>> GetUserChats()
        // {
        // var userId = _currentUserService.UserId.Value;

        // var chats = await _chatRepo.GetAll()
        //    .OrderByDescending(x => x.LastMessageDate)
        //   .Include(x => x.ChatMessages)
        // .Include(x => x.SecondUser)
        // .Include(x => x.FirstUser)
        // .Where(x => x.FirstUserId == userId || x.SecondUserId == userId)
        // .Select(x => new GetChatResponse
        // {
        //  Id = x.Id,
        // LastMessage = x.ChatMessages.OrderByDescending(x => x.CreatedDate).FirstOrDefault().Message,
        // FirstUserId = x.FirstUser.Id,
        // FirstUserName = x.FirstUser.Name,
        // SecondUserId = x.SecondUser.Id,
        // SecondUserName = x.SecondUser.Name,
        //  }).ToListAsync();

        //  return chats;
        //  }
        public async Task<PaginationResponse<GetChatMessageResponse>> GetMessagesByChatId(int chatId, PaginationRequest request)
        {
          
            var query = _chatMessageRepo.GetAll()
                .Where(x => x.ChatId == chatId)
                .OrderByDescending(x => x.CreatedDate);

            var count = await query.CountAsync();

            var messages = await query
                .Skip(request.PageIndex * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new GetChatMessageResponse
                {
                    Id = x.Id,
                    SenderId = x.SenderId,
                    ReciverId = x.ReciverId,
                    Message = x.Message,
                    CreatedDate = x.CreatedDate
                })
                .ToListAsync();

      
            return new PaginationResponse<GetChatMessageResponse>
            {
                Items = messages,
                Count = count
            };
        }
        public async Task<PaginationResponse<GetChatResponse>> GetUserChats(PaginationRequest request)
        {
            var userId = _currentUserService.UserId.Value;

          
            var query = _chatRepo.GetAll()
                .Include(chat => chat.ChatMessages)
                .Include(chat => chat.FirstUser)
                .Include(chat => chat.SecondUser)
                .Where(chat => chat.FirstUserId == userId || chat.SecondUserId == userId)
                .OrderByDescending(chat => chat.LastMessageDate)   
                .Skip(request.PageSize * request.PageIndex)       
                .Take(request.PageSize);

         
            var count = await _chatRepo.GetAll()
                .Where(chat => chat.FirstUserId == userId || chat.SecondUserId == userId)
                .CountAsync();

         
            var chats = await query
                .Select(chat => new GetChatResponse
                {
                    Id = chat.Id,

                    LastMessage = chat.ChatMessages
                        .OrderByDescending(msg => msg.CreatedDate)
                        .Select(msg => msg.Message)
                        .FirstOrDefault() ?? string.Empty,

                    FirstUserId = chat.FirstUserId,
                    FirstUserName = chat.FirstUser.Name,

                    SecondUserId = chat.SecondUserId,
                    SecondUserName = chat.SecondUser.Name,
                })
                .ToListAsync();

            // 4️⃣ Response
            return new PaginationResponse<GetChatResponse>
            {
                Items = chats,
                Count = count
            };
        }


        public async Task UpdateMessageIsRead(int messageId)
        {
            var message = await _chatMessageRepo.GetByIdAsync(messageId);
            message.IsRead = true;

            _chatMessageRepo.Update(message);
            await _chatMessageRepo.SaveChangesAsync();
        }
    }
}
