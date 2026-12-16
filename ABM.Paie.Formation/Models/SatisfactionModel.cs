namespace ABM.Paie.Formation.Models;

public sealed record SatisfactionModel(double Percentage, DateOnly Date, int SurveyedCount, int HourCount, int TrainedCount);

public sealed class Satisfaction(double percentage, DateOnly date)
{
    public double Percentage { get; } = percentage;
    public DateOnly Date { get; } = date;
    public int SurveyedCount { get; }
}

public sealed class TrainingSatisfaction(double percentage)
{
    public double Percentage { get; } = percentage;
}