public readonly record struct TeamMemberId(Guid Value);

public readonly record struct UserId(Guid Value);

public sealed class TeamMember
{
    private TeamMember() { }

    public required TeamMemberId Id { get; init; }

    public required UserId UserId { get; init; }

    public bool IsActive { get; private set; }

    internal static TeamMember Create(UserId userId)
    {
        return new TeamMember
        {
            Id = new TeamMemberId(Guid.CreateVersion7()),
            UserId = userId,
            IsActive = true,
        };
    }

    internal void Deactivate()
    {
        if (!IsActive)
        {
            throw new DomainException(Errors.IsInactive);
        }

        IsActive = false;
    }

    public static class Errors
    {
        public static readonly DomainError IsInactive = new(
            1201,
            "The team member is inactive.");
    }
}
