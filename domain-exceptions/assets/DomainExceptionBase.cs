public abstract class DomainExceptionBase : Exception
{
    protected DomainExceptionBase(
        DomainError error,
        object? parameters = null,
        Exception? innerException = null)
        : base(ErrorMessageRenderer.Render(error.MessageTemplate, parameters), innerException)
    {
        Error = error;
        Parameters = parameters;
    }

    public DomainError Error { get; }

    public object? Parameters { get; }
}
