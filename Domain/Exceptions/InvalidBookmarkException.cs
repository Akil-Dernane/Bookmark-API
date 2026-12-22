namespace Domain.Exceptions;

public sealed class InvalidBookmarkException(string message)
    : DomainException(message);