using Domain.Exceptions;
using Domain.Constants;
namespace Domain.Entities
{
    public class Collection
    {
        public Guid Id { get; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public Collection(string name, DateTime createdAt, string? description)
        {
            ValidateName(name);
            ValidateDescription(description);

            if (createdAt.Kind != DateTimeKind.Utc)
            {
                throw new InvalidCollectionException(
                    "CreatedAt must be a UTC date and time.");
            }

            Id = Guid.NewGuid();
            Name = name.Trim();
            Description = description ?? string.Empty;
            CreatedAt = createdAt;
        }

        public void Update(string name, string? description)
        {
            ValidateName(name);
            ValidateDescription(description);

            Name = name.Trim();
            Description = description ?? string.Empty;
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidCollectionException("Name is required.");

            if (name.Trim().Length > CollectionConstraints.MaxNameLength)
                throw new InvalidCollectionException($"Name cannot exceed {CollectionConstraints.MaxNameLength} characters.");
        }

        private static void ValidateDescription(string? description)
        {
            if (description?.Length > CollectionConstraints.MaxDescriptionLength)
                throw new InvalidCollectionException($"Description cannot exceed {CollectionConstraints.MaxDescriptionLength} characters.");
        }
    }
}
