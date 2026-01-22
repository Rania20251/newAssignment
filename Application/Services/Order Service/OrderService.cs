using Application.Generic_DTOs;
using Application.Repositories;
using Application.Services.CurrentUserService;
using Domin.Entittes;
using Domin.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Order_Service.DTOs
{
    public class OrderService : IOrderService
    {

        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IGenericRepository<Domin.Entittes.Service> _serviceRepo;
        private readonly ICurrentUserService _currentUserService;
        public OrderService(IGenericRepository<Order> orderRepo, IGenericRepository<Domin.Entittes.Service> serviceRepo, ICurrentUserService currentUserService)
        {
            _orderRepo = orderRepo;
            _serviceRepo = serviceRepo;
            _currentUserService = currentUserService;
        }

        public async Task RequestOrder(SaveOrderRequest request)
        {
            var service = await _serviceRepo.GetAll().Include(x => x.ServiceProvider).FirstOrDefaultAsync(x => x.Id == request.ServiceId);
            if (!service.ServiceProvider.IsAvailable)
            {
                throw new Exception("Servie Provider not available");
            }

            if (request.FromTime.TimeOfDay > request.ToTime.TimeOfDay)
            {
                throw new Exception("To time should be greter than from time");
            }

            var isAnyOrderExistinSameTime = await _orderRepo.GetAll().AnyAsync
                (
                    x => x.ServiceProviderId == service.ServiceProviderId &&
                    x.FromTime.TimeOfDay == request.FromTime.TimeOfDay &&
                    x.ToTime.TimeOfDay == request.ToTime.TimeOfDay
                );

            if (isAnyOrderExistinSameTime)
            {
                throw new Exception("Servie Provider not available");
            }

            var order = new Order
            {
                ServiceId = request.ServiceId,
                ServiceProviderId = service.ServiceProviderId,
                ClientUserId = _currentUserService.ClientUserId.Value,
                FromTime = request.FromTime,
                ToTime = request.ToTime,
                Note = request.Note,
                Status = OrderStatus.Pending,
                CreatedTime = DateTime.UtcNow,
            };

            await _orderRepo.InsertAsync(order);
            await _orderRepo.SaveChangesAsync();
        }

        public async Task<PaginationResponse<GetOrderResponse>> GetClientUserOrders(PaginationRequest request)
        {
            var clientUserId = _currentUserService.ClientUserId.Value;

         
            var query = _orderRepo.GetAll()
                .Where(x => x.ClientUserId == clientUserId)
                .Include(x => x.Service)
                    .ThenInclude(s => s.ServiceProvider)
                        .ThenInclude(sp => sp.User)
                .OrderByDescending(x => x.CreatedTime);

            var count = await query.CountAsync();

        
            var result = await query
                .Skip(request.PageSize * request.PageIndex)
                .Take(request.PageSize)
                .Select(x => new GetOrderResponse
                {
                    Id = x.Id,
                    ServiceName = x.Service.Name,
                    ServiceProviderName = x.Service.ServiceProvider.User.Name,
                    FromTime = x.FromTime,
                    ToTime = x.ToTime,
                    Note = x.Note,
                    Status = x.Status.ToString(),
                    CreatedTime = x.CreatedTime
                })
                .ToListAsync();

         
            return new PaginationResponse<GetOrderResponse>
            {
                Items = result,
                Count = count
            };
        }
        public async Task UpdateOrderStatus(UpdateOrderStatusRequest request)
        {
            var order = await _orderRepo.GetByIdAsync(request.OrderId);
            order.Status = request.Status;

            _orderRepo.Update(order);
            await _orderRepo.SaveChangesAsync();
        }

        public async Task DeleteOrder(int orderId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);

            if (order.Status != OrderStatus.Pending)
            {
                throw new Exception("Can't delete order not in progress");
            }

            _orderRepo.Delete(order);
            await _orderRepo.SaveChangesAsync();
        }
        public async Task<PaginationResponse<GetOrderResponse>> GetServiceProviderOrders(PaginationRequest request)
        {
            var serviceProviderId = _currentUserService.serviceProviderId.Value;

            var query = _orderRepo.GetAll()
                .Where(x => x.Service.ServiceProviderId == serviceProviderId)
                .Include(x => x.Service)
                    .ThenInclude(s => s.ServiceProvider)
                        .ThenInclude(sp => sp.User)
                .OrderByDescending(x => x.CreatedTime);

            var count = await query.CountAsync();

            var result = await query
                .Skip(request.PageSize * request.PageIndex)
                .Take(request.PageSize)
                .Select(x => new GetOrderResponse
                {
                    Id = x.Id,
                    ServiceName = x.Service.Name,
                    ServiceProviderName = x.Service.ServiceProvider.User.Name,
                    FromTime = x.FromTime,
                    ToTime = x.ToTime,
                    Note = x.Note,
                    Status = x.Status.ToString(),
                    CreatedTime = x.CreatedTime
                })
                .ToListAsync();

            return new PaginationResponse<GetOrderResponse>
            {
                Items = result,
                Count = count
            };
        }
    }
}
