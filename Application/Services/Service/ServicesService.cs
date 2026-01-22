using Application.Generic_DTOs;
using Application.Repositories;
using Application.Services.CurrentUserService;
using Application.Services.Service.DTOs;
using Domin.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Update.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Service
{
    public class ServicesService : IServicesService
    {
        private readonly IGenericRepository<Domin.Entittes.Service> _servicepro;
        private readonly ICurrentUserService _currentUserService;
        public ServicesService(IGenericRepository<Domin.Entittes.Service> _servicepro)
        {

            _servicepro = _servicepro;

        }

        public async Task CreatService(SaveServiceRequest request)
        {
            var sevice = new Domin.Entittes.Service
            {
                Name = request.Name,

                ServiceProviderId = _currentUserService.serviceProviderId.Value,
                Duration = request.Duration,
                Description = request.Description,  
                Price = request.Price,  
        

            };
            await _servicepro.InsertAsync(sevice);
            await _servicepro.SaveChangesAsync();   
        }

        public async Task DeleteService(int id)
        {
            var Service = await _servicepro.GetByIdAsync(id);
            if ( Service == null)
            {
                throw new Exception("Service not exsit");
                
            }
            _servicepro.Delete(Service);
            await _servicepro.SaveChangesAsync();
        }

     

        public async Task<PaginationResponse<GetservicesResponse>> GetMyServices(PaginationRequest request)
        {

            var serviceProviderId = _currentUserService.serviceProviderId.Value;
            var query = _servicepro.GetAll().OrderByDescending(x => x.Id).
                Where(x => x.ServiceProviderId == serviceProviderId)


                .Skip(request.PageSize * request.PageIndex).
                Take(request.PageSize);


            var Count = await query.CountAsync();
              var result = await query.Select(x => new GetservicesResponse
                {

                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price,
                    Duration = x.Duration,
                  




                }).ToListAsync();
            return new PaginationResponse<GetservicesResponse>
            {
                Items = result,
                Count = Count

            };
        }

        public async Task UpdateService(int id , SaveServiceRequest request)
        {

            var Service = await _servicepro.GetByIdAsync(id);   

            Service.Name = request.Name;    
            Service.Description = request.Description;  
            Service.Price = request.Price;
            Service.Duration = request.Duration;
        
            _servicepro.Update(Service);
            await _servicepro.SaveChangesAsync();
        }
        public async Task<PaginationResponse<GetservicesResponse>> GetAvailableServices(PaginationRequest request, string? name = null)
        {
            var query = _servicepro.GetAll().OrderByDescending(x => x.Id).AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(x => x.Name.Contains(name));
            }

            var Count = await query.CountAsync();

            var result = await query
                .Skip(request.PageSize * request.PageIndex)
                .Take(request.PageSize)
                .Select(x => new GetservicesResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price,
                    Duration = x.Duration
                })
                .ToListAsync();

            return new PaginationResponse<GetservicesResponse>
            {
                Items = result,
                Count = Count
            };
        }

    }

}
