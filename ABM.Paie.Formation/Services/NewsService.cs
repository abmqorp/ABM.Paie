using ABM.Paie.Formation.Enumerations;
using ABM.Paie.Formation.Models;

namespace ABM.Paie.Formation.Services;

public sealed class NewsService : INewsService
{
    private readonly IUriProvider _uriProvider;

    private readonly IEnumerable<RecapModel> _recaps;
    public IEnumerable<RecapModel> Recaps => _recaps;

    public NewsService(IUriProvider uriProvider)
    {
        _uriProvider = uriProvider;

        _recaps = Initialize().OrderByDescending(r => r.Date);
    }

    private List<RecapModel> Initialize() => [
        //new(new(2024, 12, 01),
        //    "Absences en heures mensualisées",
        //    _uriProvider.Get(AbmImage.Absences),
        //    [
        //        new("Cette formation pointue détaille toutes les subtilités du retrait des absences dans le logiciel MySilae selon les méthodes réelles ou moyennes en heures ou en calendaire.",
        //            _uriProvider.Get(AbmUri.Perfectionnement)),
        //    ];

        new(new(2025, 04, 01),
            "Nouvelles certifications",
            null, //_uriProvider.Get(AbmImage.Certifications),
            [
                new("Obtention de la certification QUALIOPI (21 mars 2025).",
                    _uriProvider.Get(AbmUri.Qualiopi),
                    "voir ma certification QUALIOPI"),
                new("Référente handicap avec 2 nouvelles formations (février et mars 2025).",
                    _uriProvider.Get(AbmUri.RefHandicap),
                    "voir mes références",
                    [
                        "Devenir référent handicap en organisme de formation ou CFA",
                        "Troubles cognitifs (« Dys », autisme) : Connaître comprendre et aménager les parcours de formation"
                    ]),
                new("20/20 à la soutenance de mi-parcours (5 avril 2025) de mon projet « Former sur le processus des déclarations sociales en paie, de A à Z, en incluant des modules d’apprentissage numérique ».",
                    _uriProvider.Get(AbmUri.Cafel2025),
                    "voir le programme du CAFEL"),
            ]),

        new(new(2025, 06, 01),
            "Diplôme CAFEL et Activ’ Challenge",
            null,
            [
                new("Participation à l’Activ’ Challenge de l’Agefiph du 2 au 20 juin 2025.",
                    _uriProvider.Get(AbmUri.HandicapActivChallenge),
                    "voir mon classement",
                    ["737 points et 834e au classement général ! Instructif et ludique :)"]),
                new("Obtention du diplôme universitaire « Chef de projet Apprentissage et Formation en Ligne » (DU CAFEL), mention très bien.",
                    _uriProvider.Get(AbmUri.CafelAttestation),
                    "voir mon attestation de fin de formation"),
            ]),

        new(new(2025, 09, 01),
            "Nouvelle rentrée universitaire !",
            null,
            [
                new("Je rempile à l’université Paris Nanterre pour un nouveau diplôme universitaire : Fondamentaux de l’Ingénierie Pédagogique pour Adultes (DU FIPA).",
                    _uriProvider.Get(AbmUri.Fipa2026),
                    "voir le programme du FIPA",
                    ["La rentrée a promis encore une belle année riche en savoir et partage..."]),
            ]),

        new(new(2026, 06, 01),
            "Diplôme FIPA",
            null,
            [
                new("Obtention du diplôme universitaire « Fondamentaux de l’Ingénierie Pédagogique pour Adultes » (DU FIPA), mention très bien.",
                    _uriProvider.Get(AbmUri.FipaAttestation),
                    "voir mon attestation de fin de formation"),
            ]),

        new(new(2026, 09, 01),
            "Jamais 2 sans 3, nouvelle rentrée universitaire !",
            null,
            [
                new("Ma dernière année universitaire avec l’université Paris Nanterre pour obtenir, cette fois, un diplôme d’État (bac +5).",
                    _uriProvider.Get(AbmUri.Fipa2026),
                    "voir le programme du FIPA",
                    [
                        "Master 2 IPFA@: Ingénieie Pédagogique en Formation d’Adultes",
                        "210 heures de stage avec la société Alassio et mémoire en cours, soutenance en juin 2027",
                    ]),
            ]),

        new(new(2026, 11, 01),
            "Formatrice indépendante - Alassio",
            null,
            [
                new("Signature d’un contrat de prestation de services avec la société Alassio pour réaliser des sessions de formation à l’utilisation du logiciel Alassio à leur demande uniquement et selon mes disponibilités.",
                    _uriProvider.Get(AbmUri.FormationsAlassio)),
            ]),

        new(new(2026, 12, 01),
            "Refonte web et formation numérique",
            null,
            [
                new("Refonte du site web ABM Paie.",
                    _uriProvider.Get(AbmUri.Maj),
                    null,
                    [
                        "Le reflet de 2 années de travail sur la charge graphique ABM Paie et sur l’orientation pédagogique de la société :",
                        "Des formations numériques paie et DSN à tous les utilisateurs de ces thématiques au quotidien.",
                    ]),
                new("Lancement de la phase de test de la première formation numérique : « La DSN et la norme NEODès : les bases ».",
                    _uriProvider.Get(AbmUri.FormationsAbmPaie)),
            ]),
    ];
}
