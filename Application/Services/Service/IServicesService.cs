using Application.Generic_DTOs;
using Application.Services.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Service
{
    public interface IServicesService
    {

        Task<PaginationResponse<GetservicesResponse>> GetMyServices(PaginationRequest request);
        Task CreatService(SaveServiceRequest request);
        Task<PaginationResponse<GetservicesResponse>> GetAvailableServices(PaginationRequest request, string? name = null);
        Task UpdateService(int id, SaveServiceRequest request);
        Task DeleteService(int id);




    }
}
