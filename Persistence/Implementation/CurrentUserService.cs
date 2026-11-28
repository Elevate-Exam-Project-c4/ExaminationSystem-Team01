using exam_system.Common.Interfaces;
using System.Security.Claims;
namespace exam_system.Persistence.Implementation
{
    public class CurrentUserService : ICurrentUserService
    {   
        public string? UserId { get; }
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public string? GetUserId()
        {
            return _httpContextAccessor.HttpContext?
            .User
            .FindFirstValue(ClaimTypes.NameIdentifier);
        }
        
    }
}
