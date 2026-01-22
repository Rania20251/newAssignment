using Application.Services.ClientUserService.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ClientUserService
{
    public interface IClientUserService
    {
        Task ClientUserRegistration(ClientUserRegistrationRequest request);
        Task<GetClientUserAccountResponse> GetClientUserAccount();
        Task UpdateClientUserAccount(ClientUserRegistrationRequest request);
    }
}
