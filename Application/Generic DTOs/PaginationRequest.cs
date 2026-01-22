using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Application.Generic_DTOs
{
    public class PaginationRequest
    {
       

        public int PageSize { get; set; } = 10;
        public int PageIndex { get; set; } = 0;
    }
}
