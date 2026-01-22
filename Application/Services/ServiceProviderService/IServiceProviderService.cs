using Application.Services.ServiceProviderService.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ServiceProviderService
{
    public  interface IServiceProviderService
    {

        Task ServiceProviderRegistration(ServiceProviderRegistrationRequest request);
        Task<GetServiceProviderAccountResponse> GetServiceProviderAccount();
        Task UpdateServicesProviderAccount(ServiceProviderRegistrationRequest request);

    }
}
