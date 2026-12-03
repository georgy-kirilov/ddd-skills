public sealed record DateRange
{
    private DateRange(DateOnly start, DateOnly end)
    {
        Start = start;
        End = end;
    }

    public DateOnly Start { get; }

    public DateOnly End { get; }

    public static DateRange Create(DateOnly start, DateOnly end)
    {
        if (end < start)
        {
            throw new DomainException(Errors.InvalidRange);
        }

        return new DateRange(start, end);
    }

    public bool Contains(DateOnly date)
    {
        return date >= Start && date <= End;
    }

    public bool Overlaps(DateRange other)
    {
        return Start <= other.End && End >= other.Start;
    }

    public static class Errors
    {
        public static readonly DomainError InvalidRange = new(
            2201,
            "The end date must not precede the start date.");
    }
}
