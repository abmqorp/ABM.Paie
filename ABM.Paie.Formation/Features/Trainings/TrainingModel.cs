namespace ABM.Paie.Formation.Features.Trainings;

public sealed record Sponsor(IEnumerable<string> Comments, DateOnly Date, string FirstName, string LastName, string Postion, string? Company = null);

public sealed class TrainingModel
{
    public enum Difficulty
    {
        Initial,
        Intermediary,
        Advanced,
    }

    public enum Type
    {
        OnSite,
        Remote,
        OnSiteOrRemote,
    }

    public sealed class Part(string title)
    {
        public string Title => title;
        public IEnumerable<string> Items { get; init; } = [];
    }

    public required string Title { get; init; }
    public string? Description { get; init; }
    public required Difficulty TrainingDifficulty { get; init; }
    public required double DurationInHours { get; init; }
    public required Type TrainingType { get; init; }
    public required string LearnerProfile { get; init; }
    public required string LearnerPrerequisite { get; init; }
    public IEnumerable<string> Objectives { get; init; } = [];
    public IEnumerable<string> FollowUp { get; init; } = [];
    public IEnumerable<Part> Program { get; init; } = [];
    public Sponsor? Sponsor { get; init; }
}
