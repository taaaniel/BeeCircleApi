namespace BeeCircle.Api.Features.Circles;

public sealed record UpdateCircleRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
}