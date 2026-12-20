using Common.Models;

namespace ABM.Paie.Formation.Models;

public sealed record NewsModel(string Title, UriModel Uri, string? Action = default, IEnumerable<string>? Descriptions = default);
