using ABM.Paie.Formation.Features.Sponsors;
using Common.Tools.Css;
using System.Collections.Immutable;

namespace ABM.Paie.Formation.Features.Trainings;

public enum TrainingDifficulty
{
    Initial,
    Intermediary,
    Advanced,
}

public enum TrainingType
{
    SelfTraining,
    OnSite,
    Remote,
    OnSiteOrRemote,
}

public sealed class TrainingPart(string title)
{
    private IEnumerable<IImmutableList<CssString>> Lists => [Descriptions, Objectives, FollowUp];

    public string Title => title;
    public ImmutableList<CssString> Descriptions { get; init; } = [];
    public ImmutableList<CssString> Objectives { get; init; } = [];
    public ImmutableList<CssString> FollowUp { get; init; } = [];

    public bool HasZeroLists => !Lists.Any(l => l.Count > 0);
    public bool HasOneList => Lists.Count(l => l.Count > 0) is 1;
}

public interface ITraining
{
    public string Title { get; init; }
    public double DurationInHours { get; init; }
}

public sealed class TrainingModel : ITraining
{
    public required string Title { get; init; }
    public string? Subtitle { get; init; }
    public string? Description { get; init; }
    public required TrainingDifficulty Difficulty { get; init; }
    public required double DurationInHours { get; init; }
    public required TrainingType Type { get; init; }
    public required string LearnerProfile { get; init; }
    public required string LearnerPrerequisite { get; init; }
    public double? AccessTimeInWeeks { get; init; }
    public (string Price, ImmutableList<CssString> Details)? Pricing { get; init; }
    public ImmutableList<CssString> Objectives { get; init; } = [];
    public ImmutableList<CssString> FollowUp { get; init; } = [];
    public ImmutableList<CssString> Resources { get; init; } = [];
    public ImmutableList<TrainingPart> Parts { get; init; } = [];
    public SponsorModel? Sponsor { get; init; }

    public bool HasDescription => Subtitle is not null || Description is not null;
}
