namespace exam_system.Features.Shared.Results
{
    public enum ErrorType
    {
        Validation,
        NotFound,
        Conflict,
        Unauthorized,
        Forbidden,
        Unexpected,
        TooManyRequests
    }
}
