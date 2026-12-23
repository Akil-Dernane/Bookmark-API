using System.ComponentModel.DataAnnotations;

namespace API.Contracts.bookmarks
{
    public class MoveBookmarkRequest
    {
        [Required]
        [NotEmptyGuid]
        public Guid TargetCollectionId { get; init; }
    }

    public class NotEmptyGuidAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            return value is Guid guid && guid != Guid.Empty;
        }
    }
}