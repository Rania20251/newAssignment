using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Service.DTOs
{
    public class SaveServiceRequest
    {
        public   string Name { get; set; }
        public int Duration{ get; set; }
        public decimal Price { get; set; }

        public String Description  { get; set; }
   

    }
}
