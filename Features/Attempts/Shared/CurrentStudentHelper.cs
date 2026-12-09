using exam_system.Common.Interfaces;
using exam_system.Features.Shared.Results;

namespace exam_system.Features.Attempts.Shared;

public static class CurrentStudentHelper
{
    public static RequestResponse<Guid> ResolveStudentId(ICurrentUserService currentUserService)
    {
        if (!Guid.TryParse(currentUserService.UserId, out var studentId))
        {
            return RequestResponse<Guid>.Fail(
                Error.Unauthorized("Student.Unauthorized", "You are not authenticated."));
        }

        return RequestResponse<Guid>.OK(studentId);
    }
}
