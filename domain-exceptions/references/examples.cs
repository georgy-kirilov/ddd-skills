public sealed partial class Profile
{
    public void Configure(
        ConfigureInput input,
        DateTimeOffset utcNow)
    {
        if (IsArchived)
        {
            throw new DomainException(Errors.IsArchived);
        }

        if (input.End is { } end && end < input.Start)
        {
            throw new DomainException(ConfigureErrors.InvalidDateRange, new
            {
                Start = input.Start,
                End = end,
            });
        }

        if (Rate == input.Rate &&
            ValidFrom == input.Start &&
            ValidTo == input.End)
        {
            return;
        }

        Rate = input.Rate;
        ValidFrom = input.Start;
        ValidTo = input.End;
        LastModifiedAt = utcNow;

        RenewConcurrencyToken();
    }

    public sealed record ConfigureInput
    {
        public required CommissionRate Rate { get; init; }

        public required DateOnly Start { get; init; }

        public required DateOnly? End { get; init; }
    }

    public static class ConfigureErrors
    {
        public static readonly DomainError InvalidDateRange = new(
            5502,
            "The end date {End} cannot precede the start date {Start}.");
    }

    private CommissionConfiguration ResolveDefaultConfiguration()
    {
        var configuration = configurations.SingleOrDefault(c => c.IsDefault);

        if (configuration is null)
        {
            throw new DomainFaultException(Errors.DefaultConfigurationNotFound, new
            {
                ProfileId = Id.Value,
            });
        }

        return configuration;
    }

    public static class Errors
    {
        public static readonly DomainError IsArchived = new(
            5501,
            "The profile is archived.");

        public static readonly DomainError DefaultConfigurationNotFound = new(
            5503,
            "The default configuration could not be resolved.");
    }
}
