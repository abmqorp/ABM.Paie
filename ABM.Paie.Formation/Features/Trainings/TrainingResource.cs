using System.Collections.Immutable;
using Model = ABM.Paie.Formation.Features.Trainings.TrainingModel;

namespace ABM.Paie.Formation.Features.Trainings;

public static class TrainingResource
{
    public static Model BasesMySilae { get; } = new()
    {
        Title = "Les bases My Silae",
        Description = "Découvrir les bases du logiciel de paie My Silae, de la création du dossier à la réalisation du cycle de paie "
            + "(des variables de paie jusqu'à l'émission de la DSN) en passant par la compréhension du principe des cotisations et des organismes.",
        TrainingDifficulty = Model.Difficulty.Initial,
        DurationInHours = 7,
        TrainingType = Model.Type.OnSiteOrRemote,
        LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
        LearnerPrerequisite = "Avoir plus d'un an de pratique sur le logiciel de paie My Silae",

        Objectives = [
            "Comprendre les différentes méthodes de retrait des absences possibles dans le logiciel de paie : My Silae",
            "Découvrir, appréhender et définir l'environnement du logiciel de paie My Silae",
            "Être capable d'importer, de créer et de monter un dossier de paie",
            "Établir un cycle de paie de la saisie de variables, réalisation du bulletin de paie à l'émission d'une DSN (Déclaration Sociale Nominative)",
            "Analyser les premières régularisations en DSN",
            "Déterminer les cotisations applicables au dossier et paramétrer les organismes en conséquence",
            "Relier les cotisations aux Feuilles de Paramétrages des Organismes Complémentaires (FPOC)",
        ],
        FollowUp = [
            "Évaluation de pré-formation",
            "Attestation de présence",
            "Questions",
            "Exercices sur la thématique abordée",
            "Évaluation à chaud de la satisfaction et des compétences",
            "Évaluation à froid de la satisfaction et des compétences (3 mois après, apprenant et commanditaire)",
        ],
        Program = [
            new ("Montage de dossier") { Items = [
                "Découvrir l'environnement My Silae",
                "Créer ou importer un dossier de paie",
                "Paramétrer la fiche société, les fiches salariés, les initialisations de cumuls",
            ]},
            new("Les cotisations et organismes") { Items = [
                "Les cotisations (régime de prévoyance obligatoire et supplémentaires)",
                "Les organismes",
                "Les Feuilles de Paramétrages des Organismes Complémentaires (FPOC)",
            ]},
            new("Le cycle de paie") { Items = [
                "Saisir les variables de paie",
                "Réaliser un bulletin de paie",
                "Réaliser une DSN",
                "Premières régularisations en DSN",
            ]},
        ],
    };

    public static Model EditionsHistoriques { get; }  = new()
    {
        Title = "Les éditions historiques – Les bases",
        Description = "Les éditions historiques utilisent un langage programmation propre au logiciel de paie My Silae proche de celui du Scriptae. "
            + "L'initiation aux éditions historiques est un premier pas vers la compréhension du Scriptae.",
        TrainingDifficulty = Model.Difficulty.Advanced,
        DurationInHours = 3.5,
        TrainingType = Model.Type.OnSiteOrRemote,
        LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
        LearnerPrerequisite = "Avoir une appétence pour le code informatique, une motivation et un intérêt professionnel sur cette thématique",

        Objectives = [
            "Identifier le langage spécifique des éditions historiques dans le logiciel de paie My Silae",
            "Distinguer un champ, une fonction et une instruction",
            "Reproduire des éditons historiques en vue de réaliser ses propres états",
        ],
        FollowUp = [
            "Évaluation de pré-formation",
            "Attestation de présence",
            "Questions",
            "Exercices sur la thématique abordée",
            "Évaluation à chaud de la satisfaction et des compétences",
            "Évaluation à froid de la satisfaction et des compétences (3 mois après, apprenant et commanditaire)",
        ],
        Program = [
            new ("La structure") { Items = [
                "Dossier / Domaine / Groupe",
                "Visualiser une édition historique",
                "Entête / Lignes",
                "Éditions historiques en synthèse",
                "Premières règles de programmation",
                "Les champs",
                "Les préfixes des champs",
                "Les options",
                "Lecture des messages d'erreur",
                "Les mots-clefs réservés",
            ]},
            new ("Les fonctions") { Items = [
                "Exemples de fonctions",
                "La logique des fonctions",
                "La structure des fonctions",
                "La marque 1 et la marque 2",
                "Les marques internes",
                "Les zones",
                "Exemple selon le libellé",
                "Les champs vs les fonctions",
                "Exemple de fonction : le Mid",
            ]},
            new("Les instructions") { Items = [
                "L'instruction If",
                "L'application du If sur les champs/fonctions",
                "Le Select Case",
            ]},
            new("Les horizons") { Items = [
                "Les dates en éditions historiques",
                "Les options",
                "L'analytique...",
            ]},
        ],
        Sponsor = new(
            [
                "« Vaste sujet ! Une formation particulièrement intéressante, qui nous a permis de gagner en autonomie et en compétences sur Silae.",
                "Nous avons apprécié le professionnalisme de Marine MARQUIS, sa parfaite maitrise du sujet, la clarté de ses explications, et "
                    + "sa capacité à rendre accessible des notions techniques. »",
            ],
            new(2025, 05, 20),
            "Laetitia",
            "Carti",
            "Responsable pole social"
        ),
    };

    public static Model AdministratifMySilae { get; } = new()
    {
        Title = "L'environnement administratif du logiciel de paie My Silae",
        Description = "De la gestion interne à la gestion client en adéquation avec les obligations DSN.",
        TrainingDifficulty = Model.Difficulty.Intermediary,
        DurationInHours = 3.5,
        TrainingType = Model.Type.OnSiteOrRemote,
        LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
        LearnerPrerequisite = "Avoir les droits administratifs adaptés sur le logiciel de paie My Silae",

        Objectives = [
            "Identifier les différents états intégrés au logiciel utiles à l'activité administrative interne au service paie",
            "Déterminer une procédure interne pour la création des utilisateurs et la gestion de leurs droits",
            "Reconnaître l'impact de tous les champs administratifs sur l'élaboration d'une DSN",
        ],
        FollowUp = [
            "Évaluation de pré-formation",
            "Attestation de présence",
            "Questions",
            "Évaluation à chaud de la satisfaction et des compétences",
            "Évaluation à froid de la satisfaction et des compétences (3 mois après, apprenant et commanditaire)",
        ],
        Program = [
            new ("Le paramétrage administratif interne et client du logiciel de paie My Silae") { Items = [
                "Les droits au niveau domaine, dossier et les droits fonctionnels des collaborateurs",
                "L'interface administrative de gestion des outils RH, comptables et financiers",
                "La distinction des paramétrages My Silae pour les besoins internes des besoins clients "
                    + "en lien avec les obligations de gestion des DSN (Déclarations Sociales Nominatives)",
            ]},
        ],
        Sponsor = new(
            ["« Une formation très enrichissante, applicable au quotidien, Marine MARQUIS nous guide dans cet environnement et maitrise son sujet. »"],
            new(2025, 05, 20),
            "Laetitia",
            "Carti",
            "Responsable pole social"
        ),
    };

    public static Model EssentielCongesPayes { get; } = new()
    {
        Title = "L'essentiel des congés payés, des primes & de l'absence maladie",
        Description = "Revoir les bases des congés payés, des primes et de l'absence maladie. Savoir repérer toutes les différentes méthodes de calcul "
            + "possibles au travers d'exercices concrets. Assimiler l'impact de ces 3 thématiques sur le salaire brut d'un salarié.",
        TrainingDifficulty = Model.Difficulty.Advanced,
        DurationInHours = 7,
        TrainingType = Model.Type.OnSite,
        LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
        LearnerPrerequisite = "Avoir plus d'un an de pratique sur le logiciel de paie My Silae",

        Objectives = [
            "Produire un profil utilisateurs de primes sur My Silae",
            "Expliquer l'impact d'une prime sur le bulletin de salaire selon son paramétrage",
            "Comprendre et distinguer les différentes méthodes de calculs des congés payés",
            "Décrire l'impact de certaines primes dans le taux horaire ou journalier du retrait des congés payés",
            "Comprendre et distinguer les différentes méthodes de calculs de l'absence maladie",
            "Décrire l'impact de certaines primes dans le taux horaire du retrait de la maladie non professionnelle",
        ],
        FollowUp = [
            "Évaluation de pré-formation",
            "Attestation de présence",
            "Questions",
            "Exercices sur la thématique abordée",
            "Évaluation à chaud de la satisfaction et des compétences",
            "Évaluation à froid de la satisfaction et des compétences (3 mois après, apprenant et commanditaire)",
        ],
        Program = [
            new ("Les primes") { Items = [
                "Les profils utilisateurs de primes sur My Silae",
                "Les caractéristiques d'une prime",
            ]},
            new ("Les congés payés") { Items = [
                "Acquisition, suivi, retenue et indemnités compensatrices de congés payés",
                "Méthode en calendaire, en ouvrable et en ouvré",
            ]},
            new("L'absence maladie non professionnelle") { Items = [
                "La méthode de retrait des absences en heures moyennes ou en heures réelles",
                "Le maintien de la maladie sur le bulletin courant ou les N salaires rétablis",
                "Le calcul des indemnités journalières de la sécurité sociale",
            ]},
            new("Primes, congés payés et maladie non professionnelle") { Items = [
                "L'impact des primes sur les congés payés et la maladie non professionnelle",
                "La loi DADDUE",
            ]},
        ],
        Sponsor = new(
            [
                "« Ayant été formés par Marine MARQUIS lorsqu'elle était en charge de la formation chez Silae et satisfait, c'est tout naturellement "
                    + "que nous avons fait appel à ses services lorsqu'elle a créé sa structure.",
                "Et nous ne regrettons pas. À l'écoute des besoins et du public, consciencieuse, pédagogue, que ce soit sur des programmes de base "
                    + "ou des formations personnalisées à la carte, nous avons toujours été enchantés de cette collaboration avec une efficacité "
                    + "et des résultats particulièrement bons.",
                "Je recommande sans réserve. »",
            ],
            new(2025, 12, 22),
            "Laurent",
            "Fenech",
            "Associé-fondateur et dirigeant",
            "Aix@compta – Audit & Conseil"
        ),
    };

    public static Model InitiationScriptae { get; } = new()
    {
        Title = "Initiation au Scriptae – Langage de programmation du logiciel de paie My Silae",
        Description = "L'initiation au langage de codification propre au logiciel de paie My Silae permet d'être plus autonome "
            + "dans la lecture des paramétrages internes au logiciel et à réaliser des petits ajustements de code sur des paramétrages basiques.",
        TrainingDifficulty = Model.Difficulty.Advanced,
        DurationInHours = 7,
        TrainingType = Model.Type.OnSite,
        LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
        LearnerPrerequisite = "Avoir réalisé la formation « Les éditions historiques – Les bases »",

        Objectives = [
            "Identifier le langage spécifique du logiciel de paie My Silae, le Scriptae",
            "Définir une variable, une fonction une instruction et une date",
            "Reproduire des paramétrages Silae courts en vue d'ajuster les primes",
        ],
        FollowUp = [
            "Évaluation de pré-formation",
            "Attestation de présence",
            "Questions",
            "Exercices sur la thématique abordée",
            "Évaluation à chaud de la satisfaction et des compétences",
            "Évaluation à froid de la satisfaction et des compétences (3 mois après, apprenant et commanditaire)",
        ],
        Program = [
            new ("Les variables") { Items = [
                "Les variables",
                "Le format des variables",
                "Le print",
            ]},
            new ("Les fonctions") { Items = [
                "Les fonctions",
                "Les fonctions imbriquées",
                "La conversion des variables",
                "Le format : Entrée → Sortie",
            ]},
            new("Les instructions") { Items = [
                "L'instruction If",
                "Le Select Case",
                "Le Do Loop",
            ]},
            new("Les dates") { Items = [
                "La logique des dates",
                "Bul.periode, Bul.date",
                "Construire une date",
                "DateADD",
            ]},
            new("Les plus") { Items = [
                "La fonction Mid",
                "Les stockVar",
                "Les stockVar initiés",
                "Les stockVar du programme",
                "Les montants particuliers",
                "Les absences",
                "Les méthodes",
            ]},
        ],
        Sponsor = new(
            [
                "« Une formation très enrichissante qui permet d'acquérir de nouvelles compétences et de mieux comprendre le langage Scriptae sur Silae.",
                "Un contenu de qualité, directement applicable dans notre quotidien. Nous recommandons vivement cette formation »",
            ],
            new(2025, 05, 20),
            "Laetitia",
            "Carti",
            "Responsable pole social"
        ),
    };

    public static Model ParametragesDsnBtp { get; } = new()
    {
        Title = "Les paramétrages du logiciel (My Silae) en vue de la DSN, dans le domaine du BTP",
        TrainingDifficulty = Model.Difficulty.Intermediary,
        DurationInHours = 2,
        TrainingType = Model.Type.Remote,
        LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
        LearnerPrerequisite = "Avoir plus d'un an de pratique sur le logiciel de paie My Silae",

        Objectives = [
            "Rappeler la méthode de paramétrage du logiciel de paie pour réaliser une DSN (Générale + FPOC)",
            "Identifier les paramétrages indispensables au non-rejet d'une DSN dans le domaine du Bâtiment",
            "Répondre aux diverses questions relatives à cette thématique",
            "Illustrer ces savoirs sur un cas précis de votre portefeuille client",
        ],
        FollowUp = [
            "Évaluation de pré-formation",
            "Attestation de présence",
            "Questions",
            "Évaluation à chaud de la satisfaction et des compétences",
            "Évaluation à froid de la satisfaction et des compétences (3 mois après, apprenant et commanditaire)",
        ],
        Program = [
            new ("Objectif DSN") { Items = [
                "Auditer son dossier de paie en vue d'une conformité DSN",
            ]},
            new ("Les FPOC") { Items = [
                "Travailler le paramétrage du logiciel de paie en ce qui concerne les Feuilles de Paramétrages des Organismes Complémentaires (FPOC)",
            ]},
            new("Questions"),
        ],
    };

    public static readonly ImmutableList<Model> List = [
        BasesMySilae,
        EditionsHistoriques,
        AdministratifMySilae,
        EssentielCongesPayes,
        InitiationScriptae,
        ParametragesDsnBtp,
    ];
}
