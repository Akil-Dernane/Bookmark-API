namespace Domain.Exceptions;

public sealed class InvalidCollectionException(string message)
    : DomainException(message);