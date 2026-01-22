using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Order_Service.DTOs
{
    public class GetOrderResponse
    {
        public int Id { get; set; }
        public string ServiceName { get; set; }
        public string ServiceProviderName { get; set; }
        public DateTime FromTime { get; set; }
        public DateTime ToTime { get; set; }
        public string? Note { get; set; }
        public string Status { get; set; }
        public DateTime CreatedTime { get; set; }
    }
}
