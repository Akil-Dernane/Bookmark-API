namespace Application.Features.Collections.MergeCollections
{
    public record MergeCollectionsCommand(
       Guid TargetCollectionId,
       Guid SourceCollectionId);
}
