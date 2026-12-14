using exam_system.Features.GetCurrentUser.Queries;
using exam_system.Features.Shared.Results;
using MediatR;
using Org.BouncyCastle.Bcpg;
using System.Security.Claims;

namespace exam_system.Features.GetCurrentUser.Handlers
{
    public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, RequestResponse<string>>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public GetCurrentUserQueryHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<RequestResponse<string>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if(user?.Identity?.IsAuthenticated != true)
            {
                return RequestResponse<string>.Fail(Error.Unauthorized(
                "User.Unauthorized",
                "User is not authenticated."));
            }
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if(string.IsNullOrEmpty(userId))
            {
                return RequestResponse<string>.Fail(
                Error.Unauthorized(
                    "User.InvalidIdentity",
                    "User ID was not found in the authenticated claims."));
            }
            return RequestResponse<string>.OK(userId);
        }
    }
}
