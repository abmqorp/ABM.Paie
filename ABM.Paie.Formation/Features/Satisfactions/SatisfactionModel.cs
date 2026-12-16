using ABM.Paie.Formation.Features.Trainings;

namespace ABM.Paie.Formation.Features.Satisfactions;

public class SatisfactionModel(DateOnly update, bool complete = false)
{
    public DateOnly Update => update;
    public bool Complete => complete;
    public double? Percentage => ComputeSatisfactionPercentage();
    public int SurveyedCount => Details.Select(d => d.SurveyedCount).DefaultIfEmpty(0).Sum();
    public int TrainedCount => Details.Select(d => d.TrainedCount).DefaultIfEmpty(0).Sum();
    public double SurveyedPercentage => (double)SurveyedCount / TrainedCount;
    public int SurveyedTrainingCount => Details.Count(d => d.SurveyedCount > 0);
    public IEnumerable<string> Comments => Details.SelectMany(t => t.StrongPoints);
    public required IEnumerable<TrainingSatisfactionModel> Details { get; init; }

    private double? ComputeSatisfactionPercentage() => SurveyedCount is 0
        ? null
        : Details.Sum(d => d.Percentage * d.SurveyedCount) / SurveyedCount;
}

public sealed class TrainingSatisfactionModel(TrainingModel training, double percentage, uint surveyedCount, uint trainedCount)
{
    public TrainingModel Training => training;
    public double Percentage => percentage;
    public int SurveyedCount => checked((int)surveyedCount);
    public int TrainedCount => checked((int)trainedCount);
    public IEnumerable<string> StrongPoints { get; init; } = [];
    public IEnumerable<string> WeakPoints { get; init; } = [];
    public bool HasComments => StrongPoints.Any() && WeakPoints.Any();
}
