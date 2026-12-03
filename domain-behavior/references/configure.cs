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

        if (input.End < input.Start)
        {
            throw new DomainException(ConfigureErrors.InvalidDateRange);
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
            1103,
            "The end date cannot precede the start date.");
    }
}
