using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.CurrentUserService
{
    public  interface ICurrentUserService
    {
        int? UserId { get; }
        int? serviceProviderId { get; }
        int? ClientUserId { get; }
        string? Name { get; }
        string? Email { get; }
        string? MobilePhone { get; }
        string? Role { get; }
    }
}
