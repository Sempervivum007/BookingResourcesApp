namespace Application.DTOs.Resources
{
    public sealed record CreateResourceRequest(string Name, string Type, int Capacity);
}