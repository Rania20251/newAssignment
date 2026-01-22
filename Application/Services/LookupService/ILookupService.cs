using Application.Services.ClientUserService.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ClientUserService
{
    public interface ILookupService
    {
        Task<List<GetLookupResponse>> GetAllServiceCategories();
    }
}
