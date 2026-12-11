namespace BeeCircle.Api.Features.Circles;

public sealed record CreateCircleRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}