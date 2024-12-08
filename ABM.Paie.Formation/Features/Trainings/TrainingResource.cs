using Common.Tools.Css;
using System.Collections.Immutable;
using Model = ABM.Paie.Formation.Features.Trainings.TrainingModel;

namespace ABM.Paie.Formation.Features.Trainings;

public static class TrainingResource
{
    public static class AbmPaie
    {
        private static ImmutableList<CssString> Resources { get; } = [
            "La plateforme d’appentissage Moodle présente des forums de discussions à chacun des chapitres pour partager, "
                + "échanger et s’aider tout au long de la formation. Ces forums sont supervisés par le formateur ABM Paie.",
            "Une bibliothèque interactive de l’ensemble des rubriques de la version actuelle du cahier technique de la norme NEODèS, abordé tout au long de la formation.",
            "Un lien vers les sites : net-entreprises.fr et msa.fr",
            "Supports de formation",
            "Cartes mentales",
            "Un retour d’expérience d’une durée de 1h15 en visio (Microsoft Teams) avec le formateur ABM Paie pour co-construire le savoir "
                + "en fonction des remarques de chacun des apprenants présents.",
        ];

        public static Model DsnNormeNeodesBases { get; } = new()
        {
            Title = "La DSN et la norme NEODèS : Les bases",
            Subtitle = "DSN (DSN_Norme_NEODeS)",
            Description = "Découvrez le vocabulaire et les bases nécessaires à la compréhension des Déclarations Sociales Nominatives (DSN) "
                + "au travers de la lecture de la Norme d’Échange Optimisée des Données Sociales (NEODèS).",
            Difficulty = TrainingDifficulty.Initial,
            DurationInHours = 7,
            Type = TrainingType.SelfTraining,
            LearnerProfile = "Personne dont le métier est en lien avec la gestion de la paie",
            LearnerPrerequisite = "Avoir réalisé le test de positionnement « La DSN et la norme NEODèS : Les bases »",
            AccessTimeInWeeks = 2,

            Pricing = ("650 € HT par apprenant", [
                new("Remise de 50 € par chapitre réussi au test de positionnement « La DSN et la norme NEODèS : Les bases »", "small italic"),
                new("Si note > 10/20 au chapitre 1 « La norme NEODèS »", "small italic"),
                new("Si note > 5/10 au chapitre 2 « Les données déclarées en DSN »", "small italic"),
                new("Si note > 10/20 au chapitre 23 « L’introduction aux caractéristiques »", "small italic"),
                new("Il est fortement recommandé de suivre cette formation dans son intégralité.", "small italic bold"),
            ]),
            Objectives = [
                "Définir la DSN et le cahier technique de la norme NEODèS dans la sphère sociale (paie)",
                "Décrire l’ensemble de la charte graphique du cahier technique de la norme NEODèS",
                "Reconnaître les différents contrôles grâce à la connaissance du vocabulaire « DSN » en adéquation avec le cahier technique de la norme NEODèS",
            ],
            FollowUp = [
                "Évaluation de pré-formation",
                "17 évaluations formatives soit 51 questions non notées",
                "QCM, 50 questions identiques au test de positionnement pour apprécier sa progression",
                "Évaluation sommative (X questions – en cours de réalisation)",
                "Retour d’expérience",
                "Certificat de réalisation",
                "Évaluation à chaud de la satisfaction et des compétences",
                "Évaluation à froid de la satisfaction et des compétences (3 mois après, apprenant et commanditaire)",
            ],
            Resources = Resources,
            Parts = [
                new("La norme NEODèS") {
                    Descriptions = ["Ce chapitre évoque la mise en place de la Déclaration Sociale Nominative (DSN) et "
                        + "de la Norme d’Échange Optimisée des Données Sociales (NEODèS) dans la sphère sociale."],
                    Objectives = [
                        "Définir la place de la DSN dans la sphère sociale",
                        "Identifier les élements de base d’une déclaration sociale nominative",
                    ],
                    FollowUp = [
                        "Évaluation formative (3 questions non notées)",
                        "QCM (9 questions non notées pour évaluer sa progression)",
                    ],
                },
                new("Les données déclarées en DSN") {
                    Descriptions = ["Ce chapitre évoque le périmètre des données déclarées en DSN, en partant de l’architecture "
                        + "de l’ensemble des informations contenues dans le cahier technique de la norme NEODèS pour "
                        + "arriver aux données transmises en DSN."],
                    Objectives = [
                        "Décrire l’architecture globale d’une déclaration sociale nominative",
                        "Reformuler l’origine de l’identifiant officiel d’une rubrique en DSN",
                    ],
                    FollowUp = [
                        "3 évaluations formatives (9 questions non notées)",
                        "QCM (6 questions non notées pour évaluer sa progression)",
                    ],
                },
                new("L’introduction aux caractéristiques") {
                    Descriptions = ["Ce chapitre évoque les premières définitions qui caractérisent un bloc et une rubrique "
                        + "et introduit la notion de charte graphique des rubriques"
                        + "au cœur du cahier technique de la norme NEODèS."],
                    Objectives = [
                        "Citer les définitions qui caractérisent un bloc et une rubrique",
                        "Reconnaître la charte graphique qui accompagne une rubrique",
                    ],
                    FollowUp = [
                        "4 évaluations formatives (12 questions non notées)",
                        "QCM (4 questions non notées pour évaluer sa progression)",
                    ],
                },
                new("Les différents contrôles") {
                    Descriptions = ["Ce chapitre présente quelques premiers contrôles intrinsèques "
                        + "au cahier technique de la norme NEODèS "
                        + "et introduit l’importance des contrôles pour règlementer les données transmises en "
                        + "sensibilisant aux nombreux contrôles déjà sécurisés par les éditeurs de logiciel de paie."],
                    Objectives = [
                        "Distinguer les différents contrôles présents dans la charte graphique des rubriques",
                        "Expliquer les interactions des rubriques entre elles et avec le domaine social, plus particulièrement de la paie, "
                            + "grâce aux vigilances apportées par les contrôles du cahier technique de la norme NEODèS",
                    ],
                    FollowUp = [
                        "2 évaluations formatives (6 questions non notées)",
                        "QCM (5 questions non notées pour évaluer sa progression)",
                    ],
                },
                new("Les contrôles de structure") {
                    Descriptions = [
                        "Ce chapitre travaille en profondeur les contrôles de structure, "
                            + "à la fois au niveau des blocs et leurs impacts sur les différents modèles de déclaration, "
                            + "ainsi qu’au niveau des rubriques en présentant les tableaux des usages des rubriques et invocations des contrôles."
                    ],
                    Objectives = [
                        "Décrire les engagements de la DSN au titre de l’identification des blocs et des rubriques",
                        "Ordonner les blocs dans un modèle de déclaration",
                        "Citer les impacts des contrôles de structure au niveau des blocs et des rubriques",
                        "Décomposer la charte graphique des rubriques pour prédire leur usage dans le cahier technique de la norme NEODèS",
                    ],
                    FollowUp = [
                        "4 évaluations formatives (12 questions non notées)",
                        "QCM (10 questions non notées pour évaluer sa progression)",
                    ],
                },
                new("La règlementation DSN") {
                    Descriptions = ["Ce chapitre évoque la réglementation DSN du périmètre étudié dans la formation, des "
                        + "possibilités d’envoi aux dates limites d’envoi. L’architecture de ce chapitre donne de "
                        + "nombreuses informations au travers de toutes ses questions (fortement recommandées) "
                        + "pour principalement travailler les interactions entre les rubriques et les points de vigilance "
                        + "primordiaux des contrôles intrinsèques au cahier technique de la norme NEODèS."],
                    Objectives = [
                        "Rappeler le premier cadre réglementaire de la DSN",
                        "Détecter les différents modèles de déclaration",
                        "Interpréter les contrôles DSN pour expliquer les interactions entre les rubriques au regard de la règlemention spécifique au domaine de la paie"
                    ],
                    FollowUp = [
                        "3 évaluations formatives (9 questions non notées)",
                        "QCM (16 questions non notées pour évaluer sa progression)",
                    ],
                },
                new("Évaluation sommative"),
                new("Retour d’expérience") {
                    Descriptions = [
                        "Échange synchrone d’une durée de 1h15 en visio avec le formateur ABM Paie pour co-construire le savoir "
                            + "en fonction des remarques de chacun des apprenants présents.",
                        "L’échange reste dans le périmètre du savoir à acquérir dans cette formation : « La DSN et la norme NEODèS : Les bases » et "
                            + "indépendant de tous logiciels de paie.",
                        "Un temps est consacré à la réalisation du questionnaire de satisfaction à chaud. Votre présence est donc obligatoire et "
                            + "conditionne la remise de votre certificat de réalisation. Cet échange est programmé toutes les 2 semaines et "
                            + "votre inscription se fait directement depuis la plateforme d’apprentissage Moodle."
                    ],
                },
            ],
        };
    }

    public static class Silae
    {
        private static ImmutableList<CssString> Resources { get; } = [
            "Le formateur",
            "Les supports de formation",
            "Microsoft Teams",
            "Le logiciel de paie My Silae",
        ];

        public static Model BasesMySilae { get; } = new()
        {
            Title = "Les bases My Silae",
            Description = "Découvrir les bases du logiciel de paie My Silae, de la création du dossier à la réalisation du cycle de paie "
                + "(des variables de paie jusqu’à l’émission de la DSN) en passant par la compréhension du principe des cotisations et des organismes.",
            Difficulty = TrainingDifficulty.Initial,
            DurationInHours = 7,
            Type = TrainingType.OnSiteOrRemote,
            LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
            LearnerPrerequisite = "Avoir plus d’un an de pratique sur le logiciel de paie My Silae",
            AccessTimeInWeeks = 3,

            Objectives = [
                "Comprendre les différentes méthodes de retrait des absences possibles dans le logiciel de paie : My Silae",
                "Découvrir, appréhender et définir l’environnement du logiciel de paie My Silae",
                "Être capable d’importer, de créer et de monter un dossier de paie",
                "Établir un cycle de paie de la saisie de variables, réalisation du bulletin de paie à l’émission d’une DSN (Déclaration Sociale Nominative)",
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
            Resources = Resources,
            Parts = [
                new ("Montage de dossier") { Objectives = [
                    "Découvrir l’environnement My Silae",
                    "Créer ou importer un dossier de paie",
                    "Paramétrer la fiche société, les fiches salariés, les initialisations de cumuls",
                ]},
                new("Les cotisations et organismes") { Objectives = [
                    "Les cotisations (régime de prévoyance obligatoire et supplémentaires)",
                    "Les organismes",
                    "Les Feuilles de Paramétrages des Organismes Complémentaires (FPOC)",
                ]},
                new("Le cycle de paie") { Objectives = [
                    "Saisir les variables de paie",
                    "Réaliser un bulletin de paie",
                    "Réaliser une DSN",
                    "Premières régularisations en DSN",
                ]},
            ],
        };

        public static Model EditionsHistoriques { get; }  = new()
        {
            Title = "Les éditions historiques : Les bases",
            Description = "Les éditions historiques utilisent un langage programmation propre au logiciel de paie My Silae proche de celui du Scriptae. "
                + "L’initiation aux éditions historiques est un premier pas vers la compréhension du Scriptae.",
            Difficulty = TrainingDifficulty.Advanced,
            DurationInHours = 3.5,
            Type = TrainingType.OnSiteOrRemote,
            LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
            LearnerPrerequisite = "Avoir une appétence pour le code informatique, une motivation et un intérêt professionnel sur cette thématique",
            AccessTimeInWeeks = 3,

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
            Resources = Resources,
            Parts = [
                new ("La structure") { Objectives = [
                    "Dossier / Domaine / Groupe",
                    "Visualiser une édition historique",
                    "Entête / Lignes",
                    "Éditions historiques en synthèse",
                    "Premières règles de programmation",
                    "Les champs",
                    "Les préfixes des champs",
                    "Les options",
                    "Lecture des messages d’erreur",
                    "Les mots-clefs réservés",
                ]},
                new ("Les fonctions") { Objectives = [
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
                new("Les instructions") { Objectives = [
                    "L’instruction If",
                    "L’application du If sur les champs/fonctions",
                    "Le Select Case",
                ]},
                new("Les horizons") { Objectives = [
                    "Les dates en éditions historiques",
                    "Les options",
                    "L’analytique...",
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
            Title = "L’environnement administratif du logiciel de paie My Silae",
            Description = "De la gestion interne à la gestion client en adéquation avec les obligations DSN.",
            Difficulty = TrainingDifficulty.Intermediary,
            DurationInHours = 3.5,
            Type = TrainingType.OnSiteOrRemote,
            LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
            LearnerPrerequisite = "Avoir les droits administratifs adaptés sur le logiciel de paie My Silae",
            AccessTimeInWeeks = 3,

            Objectives = [
                "Identifier les différents états intégrés au logiciel utiles à l’activité administrative interne au service paie",
                "Déterminer une procédure interne pour la création des utilisateurs et la gestion de leurs droits",
                "Reconnaître l’impact de tous les champs administratifs sur l’élaboration d’une DSN",
            ],
            FollowUp = [
                "Évaluation de pré-formation",
                "Attestation de présence",
                "Questions",
                "Évaluation à chaud de la satisfaction et des compétences",
                "Évaluation à froid de la satisfaction et des compétences (3 mois après, apprenant et commanditaire)",
            ],
            Resources = Resources,
            Parts = [
                new ("Le paramétrage administratif interne et client du logiciel de paie My Silae") { Objectives = [
                    "Les droits au niveau domaine, dossier et les droits fonctionnels des collaborateurs",
                    "L’interface administrative de gestion des outils RH, comptables et financiers",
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
            Title = "L’essentiel des congés payés, des primes & de l’absence maladie",
            Description = "Revoir les bases des congés payés, des primes et de l’absence maladie. Savoir repérer toutes les différentes méthodes de calcul "
                + "possibles au travers d’exercices concrets. Assimiler l’impact de ces 3 thématiques sur le salaire brut d’un salarié.",
            Difficulty = TrainingDifficulty.Advanced,
            DurationInHours = 7,
            Type = TrainingType.OnSite,
            LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
            LearnerPrerequisite = "Avoir plus d’un an de pratique sur le logiciel de paie My Silae",
            AccessTimeInWeeks = 3,

            Objectives = [
                "Produire un profil utilisateurs de primes sur My Silae",
                "Expliquer l’impact d’une prime sur le bulletin de salaire selon son paramétrage",
                "Comprendre et distinguer les différentes méthodes de calculs des congés payés",
                "Décrire l’impact de certaines primes dans le taux horaire ou journalier du retrait des congés payés",
                "Comprendre et distinguer les différentes méthodes de calculs de l’absence maladie",
                "Décrire l’impact de certaines primes dans le taux horaire du retrait de la maladie non professionnelle",
            ],
            FollowUp = [
                "Évaluation de pré-formation",
                "Attestation de présence",
                "Questions",
                "Exercices sur la thématique abordée",
                "Évaluation à chaud de la satisfaction et des compétences",
                "Évaluation à froid de la satisfaction et des compétences (3 mois après, apprenant et commanditaire)",
            ],
            Resources = Resources,
            Parts = [
                new ("Les primes") { Objectives = [
                    "Les profils utilisateurs de primes sur My Silae",
                    "Les caractéristiques d’une prime",
                ]},
                new ("Les congés payés") { Objectives = [
                    "Acquisition, suivi, retenue et indemnités compensatrices de congés payés",
                    "Méthode en calendaire, en ouvrable et en ouvré",
                ]},
                new("L’absence maladie non professionnelle") { Objectives = [
                    "La méthode de retrait des absences en heures moyennes ou en heures réelles",
                    "Le maintien de la maladie sur le bulletin courant ou les N salaires rétablis",
                    "Le calcul des indemnités journalières de la sécurité sociale",
                ]},
                new("Primes, congés payés et maladie non professionnelle") { Objectives = [
                    "L’impact des primes sur les congés payés et la maladie non professionnelle",
                    "La loi DADDUE",
                ]},
            ],
            Sponsor = new(
                [
                    "« À l’écoute des besoins et du public, consciencieuse, pédagogue [...].",
                    "Je recommande sans réserve. »",
                ],
                new(2025, 12, 22),
                "Laurent",
                "Fenech",
                "Expert-comptable"
            ),
        };

        public static Model InitiationScriptae { get; } = new()
        {
            Title = "Initiation au Scriptae : Langage de programmation du logiciel de paie My Silae",
            Description = "L’initiation au langage de codification propre au logiciel de paie My Silae permet d’être plus autonome "
                + "dans la lecture des paramétrages internes au logiciel et à réaliser des petits ajustements de code sur des paramétrages basiques.",
            Difficulty = TrainingDifficulty.Advanced,
            DurationInHours = 7,
            Type = TrainingType.OnSite,
            LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
            LearnerPrerequisite = "Avoir réalisé la formation « Les éditions historiques – Les bases »",
            AccessTimeInWeeks = 3,

            Objectives = [
                "Identifier le langage spécifique du logiciel de paie My Silae, le Scriptae",
                "Définir une variable, une fonction une instruction et une date",
                "Reproduire des paramétrages My Silae courts en vue d’ajuster les primes",
            ],
            FollowUp = [
                "Évaluation de pré-formation",
                "Attestation de présence",
                "Questions",
                "Exercices sur la thématique abordée",
                "Évaluation à chaud de la satisfaction et des compétences",
                "Évaluation à froid de la satisfaction et des compétences (3 mois après, apprenant et commanditaire)",
            ],
            Resources = Resources,
            Parts = [
                new ("Les variables") { Objectives = [
                    "Les variables",
                    "Le format des variables",
                    "Le print",
                ]},
                new ("Les fonctions") { Objectives = [
                    "Les fonctions",
                    "Les fonctions imbriquées",
                    "La conversion des variables",
                    "Le format : Entrée → Sortie",
                ]},
                new("Les instructions") { Objectives = [
                    "L’instruction If",
                    "Le Select Case",
                    "Le Do Loop",
                ]},
                new("Les dates") { Objectives = [
                    "La logique des dates",
                    "Bul.periode, Bul.date",
                    "Construire une date",
                    "DateADD",
                ]},
                new("Les plus") { Objectives = [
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
                    "« Une formation très enrichissante qui permet d’acquérir de nouvelles compétences et de mieux comprendre le langage Scriptae sur My Silae.",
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
            Difficulty = TrainingDifficulty.Intermediary,
            DurationInHours = 2,
            Type = TrainingType.Remote,
            LearnerProfile = "Utilisateurs du logiciel de paie My Silae",
            LearnerPrerequisite = "Avoir plus d’un an de pratique sur le logiciel de paie My Silae",
            AccessTimeInWeeks = 3,

            Objectives = [
                "Rappeler la méthode de paramétrage du logiciel de paie pour réaliser une DSN (Générale + FPOC)",
                "Identifier les paramétrages indispensables au non-rejet d’une DSN dans le domaine du Bâtiment",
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
            Resources = Resources,
            Parts = [
                new ("Objectif DSN") { Objectives = [
                    "Auditer son dossier de paie en vue d’une conformité DSN",
                ]},
                new ("Les FPOC") { Objectives = [
                    "Travailler le paramétrage du logiciel de paie en ce qui concerne les Feuilles de Paramétrages des Organismes Complémentaires (FPOC)",
                ]},
                new("Questions"),
            ],
        };
    }
}
