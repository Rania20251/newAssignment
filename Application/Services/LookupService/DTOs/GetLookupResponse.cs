using Domin.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.ClientUserService.DTOs
{
    public class GetLookupResponse
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public ServiceCategoryeEnum Code { get; set; }
    }
}
