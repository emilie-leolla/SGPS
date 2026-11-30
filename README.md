# SGPS — Système de Gestion des Performances Scolaires

Application console en C# qui aide un établissement scolaire à gérer ses élèves, enseignants, matières et notes, puis à calculer automatiquement :

- le taux de réussite de l'établissement ;
- les moyennes (établissement, classe, élève, matière) et l'âge moyen par classe ;
- la liste des élèves éligibles à la bourse (moyenne ≥ 15/20) ;
- la liste des enseignants éligibles à la prime (moyenne de leurs élèves ≥ 15/20).

Les données sont gardées dans des listes en mémoire (pas de base de données).

## Lancer l'application

1. Installer le **SDK .NET 8** : https://dotnet.microsoft.com/download
2. Récupérer le projet :

   ```bash
   git clone ADRESSE-DU-DEPOT
   cd SGPS
   ```

3. Lancer :

   ```bash
   dotnet run
   ```

Des données de démonstration sont chargées au démarrage (10 élèves, 4 enseignants, 5 matières et leurs notes).

## Organisation du code (architecture MVC)

| Dossier / fichier | Rôle |
| --- | --- |
| `Models/` | Les classes métier : `Personne` (abstraite), `Eleve`, `Enseignant`, `Matiere`, `Note` |
| `Repositories/` | `IRepository<T>` (interface) et `RepositoryImpl<T>` (stockage dans des `List<T>`) |
| `Services/` | `IService` (les 8 méthodes) et `ServiceImpl` (règles de gestion et calculs) |
| `Controllers/` | `Controller` : reçoit le choix du menu et appelle le bon service |
| `Views/` | Les écrans : menus, saisies, listes et résultats (classes sans interface) |
| `Exceptions/` | Les exceptions personnalisées (`ElementIntrouvableException`, `DonneeInvalideException`) |
| `Data/` | Les données de démonstration |
| `docs/` | Cahier des charges, diagrammes et fiche de tests |
| `Program.cs` | Démarrage de l'application |

## Règles principales

- Une note est comprise entre 0 et 20.
- La moyenne d'un élève tient compte des coefficients des matières.
- Un élève a réussi si sa moyenne est d'au moins 10/20.
- Bourse : moyenne ≥ 15/20. Prime : moyenne des élèves de l'enseignant ≥ 15/20.
- Une erreur de saisie affiche un message ; l'application ne se ferme qu'avec le choix 0.

## Membres du groupe

- BELLA MARIE JACQUIE
- ATTIFE TALHA LEOLLA EMILIE
- FONDJO LETHICIA
- TCHOUAMO JULIE


Encadré par : M. FONKOUA TATANG NOEL KEVIN — Institut Universitaire de la Côte, année académique 2026-2027.