namespace Application.DTOs.Resources
{
    public sealed record ResourceResponse(
    Guid Id,
    string Name,
    string Type,
    int Capacity,
    bool IsActive);
}