namespace Application.Features.Collections.GetCollection
{
    public record CollectionDto
    (
        Guid Id,
        string Name,
        string Description,
        DateTime CreatedAt
     );
}
    