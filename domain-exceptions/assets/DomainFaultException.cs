public sealed class DomainFaultException(
    DomainError error,
    object? parameters = null,
    Exception? innerException = null)
    : DomainExceptionBase(error, parameters, innerException)
{
}
