namespace ABM.Paie.Formation.Features.Sponsors;

public sealed record SponsorModel(IEnumerable<string> Comments, DateOnly Date, string FirstName, string LastName, string Position, string? Company = null);
