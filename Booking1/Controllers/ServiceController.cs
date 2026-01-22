using Application.Generic_DTOs;
using Application.Services.Service;
using Application.Services.Service.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Booking1.Controllers
{
    [Authorize(Roles = "ServiceProvider")]
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        private readonly IServicesService _service;




        public ServiceController(IServicesService service) { 
        
        
        _service = service;
        
        
        }

      
        [HttpPost("CreatService")]
        public async Task<IActionResult> CreatService([FromBody]SaveServiceRequest request)
        {

            await _service.CreatService(request);

            return Ok();


        }
    
        [HttpPost("UpdateService")]
        public async Task<IActionResult> UpdateService(int id ,[FromBody] SaveServiceRequest request)
        {

            await _service.UpdateService(id ,request);

            return Ok();


        }
   
        [HttpDelete("DeleteService")]
        public async Task<IActionResult> DeleteService(int id)
        {

            await _service.DeleteService(id);

            return Ok();


        }
     
 [HttpPost("GetMyServices")]
        public async Task<IActionResult> GetMyServices([FromBody] PaginationRequest request)
        {

      var response =      await _service.GetMyServices(request);

            return Ok(response);


        }
        [HttpPost("GetAvailableServices")]
        public async Task<IActionResult> GetAvailableServices([FromBody] PaginationRequest request, [FromQuery] string? name = null)
        {
            if (request == null)
                return BadRequest("Pagination request cannot be null.");

            var response = await _service.GetAvailableServices(request, name);
            return Ok(response);
        }
    }
}
