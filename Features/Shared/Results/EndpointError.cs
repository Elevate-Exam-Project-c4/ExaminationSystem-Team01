namespace exam_system.Features.Shared.Results
{
    public sealed record EndpointError(
        string Code,
        string Description,
        string Type,
        string? Field = null);
}