using Application.Repositories;
using Application.Services.ClientUserService.DTOs;
using Domin.Entittes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ClientUserService
{
    public class LookupService:ILookupService
    {
        private readonly IGenericRepository<ServiceCategory> _serviceCategoryRepo;
        public LookupService(IGenericRepository<ServiceCategory> serviceCategoryRepo)
        {
            _serviceCategoryRepo = serviceCategoryRepo;
        }

        public async Task<List<GetLookupResponse>> GetAllServiceCategories()
        {
            var categories = await _serviceCategoryRepo.GetAll()
                .Select(sc => new GetLookupResponse
                {
                    Id = sc.Id,
                    Name = sc.Name,
                    Code = sc.Code
                }).ToListAsync();

            return categories;
        }
    }
}
