using Application.Generic_DTOs;
using Application.Services.ChatService;
using Application.Services.ChatService.DTOs;
using Domin.Entittes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Booking1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatsController : ControllerBase
    {
        private readonly IChatService _chatService;
        public ChatsController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost("SendChatMessage")]
        public async Task<IActionResult> SendChatMessage([FromBody] SendChatMessageRequest request)
        {
            await _chatService.SendChatMessage(request);
            return Ok();
        }

        [HttpPost("GetUserChats")]
        public async Task<IActionResult> GetUserChats([FromBody] PaginationRequest request)
        {
            if (request == null)
                return BadRequest("Pagination request cannot be null.");

            var response = await _chatService.GetUserChats(request);
            return Ok(response);
        }
        [HttpPost("GetMessagesByChatId")]
        public async Task<IActionResult> GetMessagesByChatId([FromQuery] int chatId, [FromBody] PaginationRequest request)
        {
            if (request == null)
                return BadRequest("Pagination request cannot be null.");

            var response = await _chatService.GetMessagesByChatId(chatId, request);
            return Ok(response);
        }
    

        [HttpPost("UpdateMessageIsRead")]
        public async Task<IActionResult> UpdateMessageIsRead(int messageId)
        {
            await _chatService.UpdateMessageIsRead(messageId);
            return Ok();
        }


    }
}
