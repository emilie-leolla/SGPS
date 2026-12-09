# SGPS — Système de Gestion des Performances Scolaires

Application console en C# réalisée dans le cadre du cours de programmation C#
(Licence professionnelle Génie logiciel, Institut Universitaire de la Côte).

SGPS permet à un établissement d'enregistrer ses élèves, ses enseignants, ses matières et ses notes,
puis de calculer automatiquement :

- le taux de réussite de l'établissement ;
- les moyennes (établissement, classe, élève, matière) et l'âge moyen par classe ;
- la liste des enseignants à primer ;
- la liste des élèves boursiers.

Les données sont gardées dans des listes en mémoire (pas de base de données).
Des données de démonstration sont chargées au lancement.

## Installation

1. Installer le **SDK .NET** depuis <https://dotnet.microsoft.com/download>.
2. Vérifier l'installation dans un terminal :

   ```bash
   dotnet --version
   ```

3. Récupérer le projet :

   ```bash
   git clone <adresse-du-dépôt>
   cd SGPS
   ```

## Lancement

Dans le dossier qui contient `SGPS.csproj` :

```bash
dotnet run
```

Le menu principal s'affiche. On tape le numéro d'un choix puis Entrée ; `0` permet de quitter.

## Organisation du projet

| Dossier | Rôle |
|---|---|
| `Models/` | Les classes du domaine : Personne, Eleve, Enseignant, Matiere, Note, et les énumérations |
| `Exceptions/` | Les exceptions personnalisées (élément introuvable, donnée invalide) |
| `Repositories/` | L'interface `IRepository` et sa classe `RepositoryImpl` qui stocke les données dans des listes |
| `Services/` | L'interface `IService` (8 méthodes) et `ServiceImpl` : règles de gestion et calculs |
| `Views/` | Les écrans de la console : menus, saisies et affichages |
| `Controllers/` | Le `Controller` qui relie les menus au Service et gère les erreurs |
| `Data/` | Les données de démonstration chargées au lancement |
| `Program.cs` | Le point de départ de l'application |

## Règles de gestion principales

- Moyenne d'un élève = somme (note × coefficient) ÷ somme des coefficients.
- Un élève réussit avec une moyenne d'au moins 10/20.
- Un élève est boursier avec une moyenne d'au moins 15/20.
- Un enseignant est à primer si la moyenne de ses élèves dans ses matières atteint 15/20.

## Membres du groupe 10

- BELLA MARIE JACQUIE
- ATTIFE TALHA LEOLLA EMILIE
- FONDJO LETHICIA
- TCHOUAMO JULIE
- DONJIO MERVEILLE DIVINE

Encadreur : M. FONKOUA TATANG NOEL KEVIN