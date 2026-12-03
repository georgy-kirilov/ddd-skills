public sealed record CommissionRate
{
    private CommissionRate(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; }

    public static CommissionRate Create(decimal value)
    {
        if (value < 0m || value > 100m)
        {
            throw new DomainException(Errors.InvalidValue);
        }

        return new CommissionRate(value);
    }

    public CommissionRate Add(CommissionRate other)
    {
        return Create(Value + other.Value);
    }

    public decimal ApplyTo(decimal amount)
    {
        return amount * Value / 100m;
    }

    public static class Errors
    {
        public static readonly DomainError InvalidValue = new(
            2101,
            "The commission rate must be between 0 and 100.");
    }
}
