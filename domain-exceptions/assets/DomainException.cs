public sealed class DomainException(
    DomainError error,
    object? parameters = null)
    : DomainExceptionBase(error, parameters)
{
}
