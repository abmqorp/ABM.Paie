namespace ABM.Paie.Formation.Models;

public class Training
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

    public sealed class Part (string title)
    {
        public string Title { get; set; } = title;
        public IEnumerable<string> Items { get; set; } = [];
    }

    public required string Title { get; set; }
    public string? Description { get; set; }
    public required Difficulty TrainingDifficulty { get; set; }
    public required double DurationInHours { get; set; }
    public required Type TrainingType { get; set; }
    public required string LearnerProfile { get; set; }
    public required string LearnerPrerequisite { get; set; }
    public IEnumerable<string> Objectives { get; set; } = [];
    public IEnumerable<string> FollowUp { get; set; } = [];
    public IEnumerable<Part> Program { get; set; } = [];
}
