
namespace Domain.Entities
{
    public class Collection
    {
        public Guid Id { get;}
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }


        public Collection(string name,DateTime createdAt, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name is Required");
            }

            if (createdAt.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException(
                    "CreatedAt must be a UTC date and time.",
                    nameof(createdAt));
            }
            Id = Guid.NewGuid();
            Name = name.Trim();

            Description = description ?? string.Empty;

            CreatedAt = createdAt;
        }
    }
}
