public readonly record struct TeamId(Guid Value);

public interface ITeam
{
    TeamId Id { get; }

    Guid ConcurrencyToken { get; }

    TeamMemberId AddMember(UserId userId);

    void DeactivateMember(TeamMemberId memberId);
}

public interface ITeamFactory
{
    ITeam Create();
}

public sealed class Team : ITeam
{
    private readonly List<TeamMember> members = [];

    private Team() { }

    public required TeamId Id { get; init; }

    public Guid ConcurrencyToken { get; private set; }

    public TeamMemberId AddMember(UserId userId)
    {
        if (members.Any(m => m.UserId == userId))
        {
            throw new DomainException(AddMemberErrors.AlreadyExists);
        }

        var member = TeamMember.Create(userId);

        members.Add(member);

        RenewConcurrencyToken();

        return member.Id;
    }

    public void DeactivateMember(TeamMemberId memberId)
    {
        var member = members.SingleOrDefault(m => m.Id == memberId);

        if (member is null)
        {
            throw new DomainException(Errors.MemberNotFound);
        }

        member.Deactivate();

        RenewConcurrencyToken();
    }

    private void RenewConcurrencyToken()
    {
        ConcurrencyToken = Guid.NewGuid();
    }

    public static class Errors
    {
        public static readonly DomainError MemberNotFound = new(
            1101,
            "The team member was not found.");
    }

    public static class AddMemberErrors
    {
        public static readonly DomainError AlreadyExists = new(
            1102,
            "The user is already a team member.");
    }

    internal sealed class Factory : ITeamFactory
    {
        public ITeam Create()
        {
            return new Team
            {
                Id = new TeamId(Guid.CreateVersion7()),
                ConcurrencyToken = Guid.NewGuid(),
            };
        }
    }
}
