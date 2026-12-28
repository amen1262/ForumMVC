# OpenTalk

OpenTalk est un forum généraliste construit avec ASP.NET Core MVC. Il permet de parcourir des catégories et des forums, de publier des discussions et des réponses, de rechercher des sujets, de suivre des discussions et de gérer les comptes selon leur rôle.

> **Your space. Your voice. Your discussions.**

## Démarrage

Prérequis : SDK .NET 10.

```powershell
dotnet run
```

L’application initialise son contenu de démonstration au démarrage. Les comptes, catégories, forums, discussions, réponses, abonnements et états de lecture sont conservés en mémoire et sont réinitialisés à chaque redémarrage.

## Comptes de démonstration

| Rôle | Identifiant | E-mail | Mot de passe |
|---|---|---|---|
| Modérateur | `admin` | `admin@opentalk.local` | `Admin123!` |
| Membre | `demo` | `demo@opentalk.local` | `Demo123!` |

Les mots de passe sont hachés au démarrage avec `PasswordHasher<Utilisateur>` ; l’application ne conserve que les empreintes hachées.

## Catégories

Le seed contient trois catégories (Technologie & Informatique, Études & Carrière, Business & Entrepreneuriat), deux forums par catégorie, trois discussions et deux réponses par discussion. Les sujets et réponses sont courts et rédigés en français.

## Fonctionnalités

- Navigation dans les catégories, les forums et les discussions.
- Création, modification et suppression logique de sujets et de réponses.
- Recherche insensible à la casse et aux accents.
- Abonnements et suivi des messages non lus.
- Gestion du profil et changement de mot de passe.
- Modération des comptes, rôles, catégories et forums.

Le compte `admin` dispose du rôle `Moderateur` ; le compte `demo` dispose du rôle `Membre`. Les permissions des actions d’administration et de publication reposent sur l’authentification par cookie et les rôles ASP.NET Core.

## Architecture

Le projet conserve l’architecture MVC existante : `Controllers` orchestre les requêtes, `Models` définit les entités, `Models/ViewModels` prépare les données des pages, `Views` contient les vues Razor, et `Data` fournit les services de compte ainsi que le dépôt mémoire `IForumRepository`. `StaticForumData` contient les données initiales du forum.

Il n’y a ni base de données ni stockage JSON : le dépôt et le magasin de comptes sont enregistrés comme singletons en mémoire.
