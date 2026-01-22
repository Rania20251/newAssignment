using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ServiceProviderService.DTOs
{
    public class ServiceProviderRegistrationRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhonNumber { get; set; }
        public string Password { get; set; }
        public int ServiceCategoryId { get; set; }
        public bool IsAvailable { get; set; }
    }
}
