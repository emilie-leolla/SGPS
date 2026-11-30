using SGPS.Exceptions;
using SGPS.Models;

namespace SGPS.Services;

/// <summary>
/// Menus 5 à 8 : taux de réussite, moyennes, enseignants à primer et élèves boursiers.
/// C'est ici que se trouvent la plupart des expressions lambda.
/// </summary>
public partial class ServiceImpl
{
    // =====================================================================
    // Outils de calcul (privés)
    // =====================================================================

    /// <summary>Coefficient d'une matière (1 si la matière n'existe plus).</summary>
    private int Coefficient(int matiereId)
    {
        return _matieres.ObtenirParId(matiereId)?.Coefficient ?? 1;
    }

    /// <summary>
    /// Moyenne générale pondérée d'un élève :
    /// somme (note × coefficient) ÷ somme des coefficients.
    /// Renvoie null si l'élève n'a aucune note.
    /// </summary>
    private double? MoyenneEleve(int eleveId)
    {
        List<Note> notesEleve = _notes.Rechercher(n => n.EleveId == eleveId);
        if (notesEleve.Count == 0)
        {
            return null;
        }
        double totalPoints = notesEleve.Sum(n => n.Valeur * Coefficient(n.MatiereId));
        int totalCoefficients = notesEleve.Sum(n => Coefficient(n.MatiereId));
        return totalPoints / totalCoefficients;
    }

    /// <summary>Tous les élèves qui ont au moins une note, avec leur moyenne.</summary>
    private List<(Eleve Eleve, double Moyenne)> ElevesNotes()
    {
        var resultat = new List<(Eleve Eleve, double Moyenne)>();
        foreach (Eleve e in _eleves.ObtenirTous())
        {
            double? moyenne = MoyenneEleve(e.Id);
            if (moyenne.HasValue)
            {
                resultat.Add((e, moyenne.Value));
            }
        }
        return resultat;
    }

    // =====================================================================
    // 5. TAUX DE RÉUSSITE
    // =====================================================================
    public double CalculerTauxReussite()
    {
        List<(Eleve Eleve, double Moyenne)> notes = ElevesNotes();
        if (notes.Count == 0)
        {
            throw new DonneeInvalideException("Aucune note enregistrée pour le moment.");
        }
        int nombreReussis = notes.Count(x => x.Moyenne >= SeuilReussite);
        return (double)nombreReussis / notes.Count * 100;
    }

    // =====================================================================
    // 6. MOYENNES ET STATISTIQUES
    // =====================================================================
    public double CalculerMoyennes(TypeMoyenne type, string? cible = null)
    {
        switch (type)
        {
            case TypeMoyenne.Etablissement:
            {
                List<(Eleve Eleve, double Moyenne)> notes = ElevesNotes();
                if (notes.Count == 0)
                {
                    throw new DonneeInvalideException("Aucune note enregistrée pour le moment.");
                }
                return notes.Average(x => x.Moyenne);
            }

            case TypeMoyenne.Classe:
            {
                string classe = VerifierCible(cible, "la classe");
                List<(Eleve Eleve, double Moyenne)> notesClasse = ElevesNotes()
                    .Where(x => Egal(x.Eleve.Classe, classe))
                    .ToList();
                if (notesClasse.Count == 0)
                {
                    throw new ElementIntrouvableException($"Aucun élève noté dans la classe {classe}.");
                }
                return notesClasse.Average(x => x.Moyenne);
            }

            case TypeMoyenne.Eleve:
            {
                string matricule = VerifierCible(cible, "le matricule");
                Eleve eleve = _eleves.Rechercher(e => Egal(e.Matricule, matricule)).FirstOrDefault()
                    ?? throw new ElementIntrouvableException($"Aucun élève avec le matricule {matricule}.");
                double? moyenne = MoyenneEleve(eleve.Id);
                if (!moyenne.HasValue)
                {
                    throw new DonneeInvalideException($"{eleve.NomComplet} n'a encore aucune note.");
                }
                return moyenne.Value;
            }

            case TypeMoyenne.Matiere:
            {
                string nom = VerifierCible(cible, "le nom de la matière");
                Matiere matiere = _matieres.Rechercher(m => Egal(m.Nom, nom)).FirstOrDefault()
                    ?? throw new ElementIntrouvableException($"Aucune matière nommée {nom}.");
                List<Note> notesMatiere = _notes.Rechercher(n => n.MatiereId == matiere.Id);
                if (notesMatiere.Count == 0)
                {
                    throw new DonneeInvalideException($"Aucune note en {matiere.Nom} pour le moment.");
                }
                return notesMatiere.Average(n => n.Valeur);
            }

            case TypeMoyenne.AgeParClasse:
            {
                string classe = VerifierCible(cible, "la classe");
                List<Eleve> elevesClasse = _eleves.Rechercher(e => Egal(e.Classe, classe));
                if (elevesClasse.Count == 0)
                {
                    throw new ElementIntrouvableException($"Aucun élève dans la classe {classe}.");
                }
                return elevesClasse.Average(e => e.Age);
            }

            default:
                throw new DonneeInvalideException("Type de moyenne inconnu.");
        }
    }

    private static string VerifierCible(string? cible, string libelle)
    {
        string texte = (cible ?? string.Empty).Trim();
        if (texte.Length == 0)
        {
            throw new DonneeInvalideException($"Veuillez indiquer {libelle}.");
        }
        return texte;
    }

    // =====================================================================
    // 7. ENSEIGNANTS ÉLIGIBLES À LA PRIME
    // =====================================================================
    public List<(Enseignant Enseignant, double Moyenne)> ObtenirEnseignantsAPrimer()
    {
        var resultat = new List<(Enseignant Enseignant, double Moyenne)>();

        foreach (Enseignant enseignant in _enseignants.ObtenirTous())
        {
            // Les matières données par cet enseignant
            List<int> sesMatieres = _matieres.Rechercher(m => m.EnseignantId == enseignant.Id)
                .Select(m => m.Id)
                .ToList();

            // Toutes les notes obtenues dans ces matières
            List<Note> sesNotes = _notes.Rechercher(n => sesMatieres.Contains(n.MatiereId));
            if (sesNotes.Count == 0)
            {
                continue;
            }

            double moyenne = sesNotes.Average(n => n.Valeur);
            if (moyenne >= SeuilPrime)
            {
                resultat.Add((enseignant, moyenne));
            }
        }

        return resultat.OrderByDescending(x => x.Moyenne).ToList();
    }

    // =====================================================================
    // 8. ÉLÈVES ÉLIGIBLES À LA BOURSE
    // =====================================================================
    public List<(Eleve Eleve, double Moyenne)> ObtenirElevesBoursiers()
    {
        return ElevesNotes()
            .Where(x => x.Moyenne >= SeuilBourse)
            .OrderByDescending(x => x.Moyenne)
            .ToList();
    }
}