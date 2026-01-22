using Application.Generic_DTOs;
using Application.Services.Order_Service.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Booking1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [Authorize(Roles = $"User")]
        [HttpPost("RequestOrder")]
        public async Task<IActionResult> RequestOrder([FromBody] SaveOrderRequest request)
        {
            await _orderService.RequestOrder(request);
            return Ok();
        }

        [Authorize(Roles = "User")]
        [HttpPost("GetClientUserOrders")]
        public async Task<IActionResult> GetClientUserOrders([FromBody] PaginationRequest request)
        {
            if (request == null)
                return BadRequest("Pagination request cannot be null.");

            var response = await _orderService.GetClientUserOrders(request);
            return Ok(response);
        }

        [Authorize(Roles = $"ServiceProvider")]
        [HttpPost("UpdateOrderStatus")]
        public async Task<IActionResult> UpdateOrderStatus([FromBody] UpdateOrderStatusRequest request)
        {
            await _orderService.UpdateOrderStatus(request);
            return Ok();
        }

        [Authorize(Roles = $"User")]
        [HttpPost("DeleteOrder")]
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            await _orderService.DeleteOrder(orderId);
            return Ok();
        }

        [Authorize(Roles = "ServiceProvider")]
        [HttpPost("GetServiceProviderOrders")]
        public async Task<IActionResult> GetServiceProviderOrders([FromBody] PaginationRequest request)
        {
            if (request == null)
                return BadRequest("Pagination request cannot be null.");

            var response = await _orderService.GetServiceProviderOrders(request);
            return Ok(response);
        }
    }
}



