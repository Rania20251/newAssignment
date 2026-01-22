using Domin.Entittes;
using Domin.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.AuthService.DTOs
{
    public class LoginResopnse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhonNumber { get; set; }
        public SystemRole RoleCode { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}
