using Application.Generic_DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Order_Service.DTOs
{
    public interface IOrderService
    {
        Task RequestOrder(SaveOrderRequest request);

        Task<PaginationResponse<GetOrderResponse>> GetClientUserOrders(PaginationRequest request);
            Task UpdateOrderStatus(UpdateOrderStatusRequest request);
        Task<PaginationResponse<GetOrderResponse>> GetServiceProviderOrders(PaginationRequest request);
        Task DeleteOrder(int orderId);
    }
}
