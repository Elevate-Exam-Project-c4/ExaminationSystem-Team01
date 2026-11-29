using exam_system.Common.Interfaces;
using System.Security.Claims;
namespace exam_system.Persistence.Implementation
{
    public class CurrentUserService : ICurrentUserService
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
                var user = _httpContextAccessor.HttpContext?.User;
                return user?.Identity?.IsAuthenticated == true
                    ? user.FindFirstValue(ClaimTypes.NameIdentifier)
                    : null;

            }
        }

    }
}
