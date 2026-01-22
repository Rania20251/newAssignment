using Application.Services.AuthService.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.AuthService
{
    public interface IAuthService
    {
        Task<LoginResopnse> Login(LoginRequest request);
        Task<string> GenerateNewAccessToken(string refreshToken);
        Task ChangeMyPassword(ChangeMyPasswordRequest request);
    }
}
