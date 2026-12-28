using ForumMVC.Models;

namespace ForumMVC.Data;

public static class StaticForumData
{
    public static IReadOnlyList<Categorie> Categories { get; }
    public static IReadOnlyList<Forum> Forums { get; }
    public static IReadOnlyList<Sujet> Discussions { get; }
    public static IReadOnlyList<Reponse> Reponses { get; }

    static StaticForumData()
    {
        var technology = new Categorie
        {
            Id = 1,
            Nom = "Technologie & Informatique",
            Description = "Développement, outils numériques et nouvelles technologies.",
            OrdreAffichage = 1
        };
        var studies = new Categorie
        {
            Id = 2,
            Nom = "Études & Carrière",
            Description = "Conseils pour apprendre, s’orienter et faire évoluer son parcours.",
            OrdreAffichage = 2
        };
        var business = new Categorie
        {
            Id = 3,
            Nom = "Business & Entrepreneuriat",
            Description = "Projets, idées d’entreprise et retours d’expérience.",
            OrdreAffichage = 3
        };
        Categories = [technology, studies, business];

        var webDevelopment = CreateForum(
            1, "Développement web", "Frameworks, bonnes pratiques et projets web.", technology);
        var digitalLife = CreateForum(
            2, "Numérique & intelligence artificielle", "Outils numériques, IA et leurs usages.", technology);
        var learning = CreateForum(
            3, "Études & méthodes", "Organisation, apprentissage et méthodes de travail.", studies);
        var careers = CreateForum(
            4, "Emploi & carrière", "Stages, premier emploi et évolution professionnelle.", studies);
        var projectIdeas = CreateForum(
            5, "Idées & projets", "Faire mûrir une idée et lancer un projet.", business);
        var independentWork = CreateForum(
            6, "Entreprendre au quotidien", "Indépendance, clients et gestion d’activité.", business);
        Forums = [webDevelopment, digitalLife, learning, careers, projectIdeas, independentWork];

        var admin = new Utilisateur
        {
            Id = 1,
            Pseudonyme = "admin",
            Email = "admin@opentalk.local",
            MotDePasseHash = string.Empty,
            Statut = StatutCompte.Actif,
            Role = RoleUtilisateur.Moderateur
        };
        var demo = new Utilisateur
        {
            Id = 2,
            Pseudonyme = "demo",
            Email = "demo@opentalk.local",
            MotDePasseHash = string.Empty,
            Statut = StatutCompte.Actif,
            Role = RoleUtilisateur.Membre
        };

        var now = DateTime.UtcNow;
        var discussions = new[]
        {
            CreateDiscussion(101, "Quel framework pour un premier site ?",
                "Je connais un peu C# et voudrais créer un petit site. Par quoi commencer ?",
                now.AddDays(-2), demo, webDevelopment, "développement", "débuter"),
            CreateDiscussion(102, "Comment mieux organiser ses révisions ?",
                "J’essaie de planifier mes révisions sans surcharger mes journées. Quelles méthodes vous aident ?",
                now.AddDays(-1).AddHours(-5), admin, learning, "études", "organisation"),
            CreateDiscussion(103, "Comment tester une idée de service local ?",
                "Avant de me lancer, j’aimerais vérifier si mon idée intéresse vraiment les habitants du quartier.",
                now.AddDays(-3), demo, projectIdeas, "projet", "entrepreneuriat")
        };
        Discussions = discussions;

        Reponses =
        [
            CreateReply(201, discussions[0], admin,
                "Pour rester dans l’écosystème C#, ASP.NET Core est un bon point de départ. Fais un petit prototype pour te familiariser.",
                discussions[0].DateCreation.AddHours(2)),
            CreateReply(202, discussions[0], demo,
                "Merci, je vais commencer par une page simple avant d’ajouter d’autres fonctionnalités.",
                discussions[0].DateCreation.AddHours(5)),
            CreateReply(203, discussions[1], demo,
                "Je révise par séances courtes et je garde un créneau pour reprendre les notions difficiles.",
                discussions[1].DateCreation.AddHours(2)),
            CreateReply(204, discussions[1], admin,
                "Prévoir des pauses et noter les priorités de la semaine m’aide aussi à garder un rythme réaliste.",
                discussions[1].DateCreation.AddHours(5)),
            CreateReply(205, discussions[2], admin,
                "Parle d’abord avec quelques personnes concernées et demande-leur ce qui leur serait vraiment utile.",
                discussions[2].DateCreation.AddHours(2)),
            CreateReply(206, discussions[2], demo,
                "Bonne idée, je peux aussi proposer un essai à petite échelle pour recueillir leurs retours.",
                discussions[2].DateCreation.AddHours(5))
        ];
    }

    public static ForumSeedData CreateSeed(IReadOnlyList<Utilisateur>? existingAccounts = null)
    {
        var categories = Categories.ToDictionary(
            category => category.Id,
            category => new Categorie
            {
                Id = category.Id,
                Nom = category.Nom,
                Description = category.Description,
                OrdreAffichage = category.OrdreAffichage
            });

        var forums = Forums.ToDictionary(
            forum => forum.Id,
            forum => new Forum
            {
                Id = forum.Id,
                Titre = forum.Titre,
                Description = forum.Description,
                DateCreation = forum.DateCreation,
                Categorie = categories[forum.Categorie.Id]
            });

        var sourceUsers = Discussions
            .Select(topic => topic.Auteur)
            .Concat(Reponses.Select(reply => reply.Auteur))
            .DistinctBy(user => user.Id);
        var seedUsers = sourceUsers.OrderBy(user => user.Id).ToArray();
        var activeAccounts = existingAccounts?
            .Where(account => account.Statut == StatutCompte.Actif)
            .ToArray();
        var users = new Dictionary<int, Utilisateur>();
        for (var index = 0; index < seedUsers.Length; index++)
        {
            var user = seedUsers[index];
            if (activeAccounts is { Length: > 0 })
            {
                users.Add(user.Id, activeAccounts[index % activeAccounts.Length]);
                continue;
            }

            var clone = new Utilisateur
            {
                Id = user.Id,
                Pseudonyme = user.Pseudonyme,
                Email = user.Email,
                MotDePasseHash = user.MotDePasseHash,
                CheminAvatar = user.CheminAvatar,
                Signature = user.Signature,
                DateInscription = user.DateInscription,
                DateValidation = user.DateValidation,
                Statut = user.Statut,
                Role = user.Role
            };
            clone.DomainesInteret.AddRange(user.DomainesInteret
                .Where(category => categories.ContainsKey(category.Id))
                .Select(category => categories[category.Id]));
            users.Add(user.Id, clone);
        }

        var discussions = Discussions.ToDictionary(
            topic => topic.Id,
            topic =>
            {
                var clone = new Sujet
                {
                    Id = topic.Id,
                    Titre = topic.Titre,
                    Contenu = topic.Contenu,
                    DateCreation = topic.DateCreation,
                    Auteur = users[topic.Auteur.Id],
                    ForumId = topic.ForumId,
                    Forum = forums[topic.Forum.Id]
                };
                clone.MotsCles.AddRange(topic.MotsCles);
                return clone;
            });

        var reponses = Reponses.ToDictionary(
            reply => reply.Id,
            reply => new Reponse
            {
                Id = reply.Id,
                Contenu = reply.Contenu,
                DateCreation = reply.DateCreation,
                Auteur = users[reply.Auteur.Id],
                Sujet = discussions[reply.Sujet.Id]
            });

        foreach (var sourceReply in Reponses)
        {
            if (sourceReply.MessageParent is null)
            {
                continue;
            }

            var parentId = sourceReply.MessageParent.Id;
            reponses[sourceReply.Id].MessageParent =
                discussions.TryGetValue(parentId, out var parentTopic)
                    ? parentTopic
                    : reponses.GetValueOrDefault(parentId);
        }

        return new ForumSeedData(
            categories.Values.OrderBy(category => category.OrdreAffichage).ToArray(),
            forums.Values.OrderBy(forum => forum.Id).ToArray(),
            discussions.Values.OrderBy(topic => topic.Id).ToArray(),
            reponses.Values.OrderBy(reply => reply.Id).ToArray());
    }

    private static Forum CreateForum(
        int id,
        string titre,
        string description,
        Categorie categorie)
    {
        return new Forum
        {
            Id = id,
            Titre = titre,
            Description = description,
            Categorie = categorie
        };
    }

    private static Sujet CreateDiscussion(
        int id,
        string titre,
        string contenu,
        DateTime dateCreation,
        Utilisateur auteur,
        Forum forum,
        params string[] motsCles)
    {
        var discussion = new Sujet
        {
            Id = id,
            Titre = titre,
            Contenu = contenu,
            DateCreation = dateCreation,
            Auteur = auteur,
            ForumId = forum.Id,
            Forum = forum
        };
        discussion.MotsCles.AddRange(motsCles);
        return discussion;
    }

    private static Reponse CreateReply(
        int id,
        Sujet discussion,
        Utilisateur auteur,
        string contenu,
        DateTime dateCreation)
    {
        return new Reponse
        {
            Id = id,
            Contenu = contenu,
            DateCreation = dateCreation,
            Auteur = auteur,
            Sujet = discussion,
            MessageParent = discussion
        };
    }

}
