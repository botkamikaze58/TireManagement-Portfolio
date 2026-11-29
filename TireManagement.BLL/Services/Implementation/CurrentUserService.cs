using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using TireManagement.BLL.Services.Abstraction;

using TireManagement.DAL.Interfaces;

namespace TireManagement.BLL.Services.Implementation
{
    public class CurrentUserService
    : ICurrentUserService
    {

        private readonly IHttpContextAccessor _httpContextAccessor;


        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }



        public string? UserId
        {
            get
            {
                return _httpContextAccessor
                    .HttpContext?
                    .User?
                    .FindFirst(
                        ClaimTypes.NameIdentifier)?.Value;
            }
        }

    }
}
