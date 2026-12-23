
using Domain.Constants;
using Domain.Exceptions;
using Domain.Services;

namespace Domain.Entities
{
    public sealed class Bookmark
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Url { get; private set; }
        public string NormalizedUrl { get; private set; }
        public string? Note { get; private set; }
        public bool IsFavorite { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public Guid CollectionId { get; private set; }

        public Bookmark(
            string title,
            string url,
            string? note,
            DateTime createdAt,
            Guid collectionId)
        {
            ValidateTitle(title);
            ValidateNote(note);
            ValidateCreatedAt(createdAt);
            ValidateCollectionId(collectionId);

            Id = Guid.NewGuid();
            Title = title.Trim();
            NormalizedUrl = UrlNormalizer.Normalize(url);
            Url = url.Trim();
            Note = note?.Trim();
            IsFavorite = false;
            CreatedAt = createdAt;
            CollectionId = collectionId;
        }

        public void Update(string title, string url, string? note)
        {
            ValidateTitle(title);
            ValidateNote(note);

            Title = title.Trim();
            NormalizedUrl = UrlNormalizer.Normalize(url);
            Url = url.Trim();
            Note = note?.Trim();
        }

        public void Favorite()
        {
            IsFavorite = true;
        }

        public void Unfavorite()
        {
            IsFavorite = false;
        }

        public void MoveTo(Guid collectionId)
        {
            ValidateCollectionId(collectionId);

            CollectionId = collectionId;
        }

        private static void ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new InvalidBookmarkException("Title is required.");

            if (title.Length > BookmarkConstraints.MaxTitleLength)
                throw new InvalidBookmarkException($"Title cannot exceed {BookmarkConstraints.MaxTitleLength} characters.");
        }

        private static void ValidateNote(string? note)
        {
            if (note?.Length > BookmarkConstraints.MaxNoteLength)
                throw new InvalidBookmarkException($"Note cannot exceed {BookmarkConstraints.MaxNoteLength} characters.");
        }

        private static void ValidateCreatedAt(DateTime createdAt)
        {
            if (createdAt.Kind != DateTimeKind.Utc)
                throw new InvalidBookmarkException("CreatedAt must be UTC.");
        }

        private static void ValidateCollectionId(Guid collectionId)
        {
            if (collectionId == Guid.Empty)
                throw new InvalidBookmarkException("CollectionId cannot be empty.");
        }
    }
}
