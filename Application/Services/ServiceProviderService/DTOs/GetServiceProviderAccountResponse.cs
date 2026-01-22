using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ServiceProviderService.DTOs
{
    public class GetServiceProviderAccountResponse
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int ServiceCategoryId { get; set; }
        public bool IsAvailable { get; set; }


    }
}
