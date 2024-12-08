using System.Collections.Immutable;
using ABM.Paie.Formation.Features.Trainings;
using Model = ABM.Paie.Formation.Features.Satisfactions.SatisfactionModel;

namespace ABM.Paie.Formation.Features.Satisfactions;

public static class SatisfactionResource
{
    public static readonly ImmutableDictionary<int, Model?> Dictionary = ImmutableDictionary.CreateRange(new KeyValuePair<int, Model?>[]
    {
        new(2028, null),
        new(2027, null),
        new(2026, new(new(2026, 10, 31))
        {
            Details = [
                new(TrainingResource.Silae.ParametragesDsnBtp, 1, 1, 1, 0) {
                    StrongPoints = ["Formation claire et rapide"],
                    WeakPoints = ["Aucun"],
                },
            ],
        }),
        new(2025, new(new(2026, 01, 01), true)
        {
            Details = [
                new(TrainingResource.Silae.EssentielCongesPayes, 0.9, 3, 3, 0) {
                    StrongPoints = [
                        "Très bon travail de préparation de la formation et support tout à fait adapté au programme.",
                        "La formation m’a enfin permis de bien comprendre la manière dont Silae traite la maladie et les congés dans les bulletins de paie.",
                        "Les exercices pratiques que nous avons fait durant la formation aident beaucoup à la compréhension des notions.",
                        "Le support remis à la fin constitue une ressource utile pour nous guider en cas de difficultés.",
                        "L’intervenant a su présenter les informations de manière structurée et compréhensible.",
                    ],
                    WeakPoints = [
                        "Différence de niveau entre des stagiaires.",
                        "Le rythme était assez soutenu, avec beaucoup d’informations transmises en un temps relativement court.",
                        "Aucun point faible à signaler.",
                    ],
                },
                new(TrainingResource.Silae.AdministratifMySilae, 0, 0, 6, 0),
                new(TrainingResource.Silae.EditionsHistoriques, 0, 0, 6, 0),
                new(TrainingResource.Silae.InitiationScriptae, 0, 0, 6, 0),
                new(TrainingResource.Silae.BasesMySilae, 0, 0, 1, 0),
            ],
        }),
    });

    public static KeyValuePair<int, Model?> Last => GetAll().FirstOrDefault();
    public static KeyValuePair<int, Model?> Latest => GetAll().FirstOrDefault(s => s.Value is not null);
    public static IEnumerable<KeyValuePair<int, Model?>> Archive => GetAll().Skip(1);
    private static IEnumerable<KeyValuePair<int, Model?>> GetAll() => Dictionary.Where(p => p.Key <= DateTime.Today.Year).OrderByDescending(s => s.Key);
}
