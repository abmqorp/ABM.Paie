using ABM.Paie.Formation.Features.Trainings;

namespace ABM.Paie.Formation.Features.Satisfactions;

public class SatisfactionModel(DateOnly update, bool complete = false)
{
    public DateOnly Update => update;
    public bool Complete => complete;
    public double? Percentage => ComputeSatisfactionPercentage();
    public int SurveyCount => Details.Select(d => d.SurveyCount).DefaultIfEmpty(0).Sum();
    public int LearnerCount => Details.Select(d => d.LearnerCount).DefaultIfEmpty(0).Sum();
    public int WithdrawalCount => Details.Select(d => d.WithdrawalCount).DefaultIfEmpty(0).Sum();
    public double SurveyPercentage => (double)SurveyCount / LearnerCount;
    public int SurveyTrainingCount => Details.Count(d => d.SurveyCount > 0);
    public double WithdrawalPercentage => (double)WithdrawalCount / LearnerCount;
    public IEnumerable<string> Comments => Details.SelectMany(t => t.StrongPoints);
    public required IEnumerable<TrainingSatisfactionModel> Details { get; init; }

    private double? ComputeSatisfactionPercentage() => SurveyCount is 0
        ? null
        : Details.Sum(d => d.Percentage * d.SurveyCount) / SurveyCount;
}

public sealed class TrainingSatisfactionModel(ITraining training, double percentage, uint surveyCount, uint learnerCount, uint withdrawalCount)
{
    public ITraining Training => training;
    public double Percentage => percentage;
    public int SurveyCount => checked((int)surveyCount);
    public int LearnerCount => checked((int)learnerCount);
    public int WithdrawalCount => checked((int)withdrawalCount);
    public IEnumerable<string> StrongPoints { get; init; } = [];
    public IEnumerable<string> WeakPoints { get; init; } = [];
    public bool HasComments => StrongPoints.Any() && WeakPoints.Any();
}
