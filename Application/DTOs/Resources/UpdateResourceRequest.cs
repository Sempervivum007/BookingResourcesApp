namespace Application.DTOs.Resources
{
    public sealed record UpdateResourceRequest(
    string Name,
    string Type,
    int Capacity,
    bool IsActive);
}