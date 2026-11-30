using SGPS.Exceptions;
using SGPS.Models;

namespace SGPS.Services;

/// <summary>
/// Menus 1 à 4 : gestion des élèves, enseignants, matières et notes.
/// </summary>
public partial class ServiceImpl
{
    // =====================================================================
    // 1. GESTION DES ÉLÈVES
    // =====================================================================
    public List<Eleve> GererEleves(Operation op, Eleve? eleve = null, string? critere = null)
    {
        switch (op)
        {
            case Operation.Lister:
                return _eleves.ObtenirTous().OrderBy(e => e.Nom).ThenBy(e => e.Prenom).ToList();

            case Operation.Ajouter:
            {
                Eleve nouveau = eleve ?? throw new DonneeInvalideException("Aucun élève à ajouter.");
                ValiderEleve(nouveau);
                if (_eleves.Rechercher(e => Egal(e.Matricule, nouveau.Matricule)).Any())
                {
                    throw new DonneeInvalideException($"Le matricule {nouveau.Matricule} est déjà utilisé.");
                }
                _eleves.Ajouter(nouveau);
                return new List<Eleve> { nouveau };
            }

            case Operation.Modifier:
            {
                Eleve modifie = eleve ?? throw new DonneeInvalideException("Aucun élève à modifier.");
                if (_eleves.ObtenirParId(modifie.Id) == null)
                {
                    throw new ElementIntrouvableException($"Aucun élève avec le numéro {modifie.Id}.");
                }
                ValiderEleve(modifie);
                if (_eleves.Rechercher(e => e.Id != modifie.Id && Egal(e.Matricule, modifie.Matricule)).Any())
                {
                    throw new DonneeInvalideException($"Le matricule {modifie.Matricule} est déjà utilisé.");
                }
                _eleves.Modifier(modifie);
                return new List<Eleve> { modifie };
            }

            case Operation.Supprimer:
            {
                int id = eleve?.Id ?? throw new DonneeInvalideException("Aucun élève à supprimer.");
                if (_eleves.ObtenirParId(id) == null)
                {
                    throw new ElementIntrouvableException($"Aucun élève avec le numéro {id}.");
                }
                // Supprimer un élève supprime aussi ses notes
                foreach (Note n in _notes.Rechercher(x => x.EleveId == id))
                {
                    _notes.Supprimer(n.Id);
                }
                _eleves.Supprimer(id);
                return new List<Eleve>();
            }

            case Operation.Rechercher:
            {
                string texte = VerifierCritere(critere);
                List<Eleve> resultats = _eleves.Rechercher(e =>
                    Contient(e.Nom, texte) || Contient(e.Prenom, texte) ||
                    Contient(e.Matricule, texte) || Contient(e.Classe, texte));
                if (resultats.Count == 0)
                {
                    throw new ElementIntrouvableException($"Aucun élève trouvé pour « {texte} ».");
                }
                return resultats;
            }

            default:
                throw new DonneeInvalideException("Opération inconnue.");
        }
    }

    private static void ValiderEleve(Eleve e)
    {
        if (string.IsNullOrWhiteSpace(e.Nom)) throw new DonneeInvalideException("Le nom est obligatoire.");
        if (string.IsNullOrWhiteSpace(e.Prenom)) throw new DonneeInvalideException("Le prénom est obligatoire.");
        if (e.Age < 3 || e.Age > 30) throw new DonneeInvalideException("L'âge d'un élève doit être compris entre 3 et 30 ans.");
        if (string.IsNullOrWhiteSpace(e.Matricule)) throw new DonneeInvalideException("Le matricule est obligatoire.");
        if (string.IsNullOrWhiteSpace(e.Classe)) throw new DonneeInvalideException("La classe est obligatoire.");
    }

    // =====================================================================
    // 2. GESTION DES ENSEIGNANTS
    // =====================================================================
    public List<Enseignant> GererEnseignants(Operation op, Enseignant? enseignant = null, string? critere = null)
    {
        switch (op)
        {
            case Operation.Lister:
                return _enseignants.ObtenirTous().OrderBy(e => e.Nom).ThenBy(e => e.Prenom).ToList();

            case Operation.Ajouter:
            {
                Enseignant nouveau = enseignant ?? throw new DonneeInvalideException("Aucun enseignant à ajouter.");
                ValiderEnseignant(nouveau);
                _enseignants.Ajouter(nouveau);
                return new List<Enseignant> { nouveau };
            }

            case Operation.Modifier:
            {
                Enseignant modifie = enseignant ?? throw new DonneeInvalideException("Aucun enseignant à modifier.");
                if (_enseignants.ObtenirParId(modifie.Id) == null)
                {
                    throw new ElementIntrouvableException($"Aucun enseignant avec le numéro {modifie.Id}.");
                }
                ValiderEnseignant(modifie);
                _enseignants.Modifier(modifie);
                return new List<Enseignant> { modifie };
            }

            case Operation.Supprimer:
            {
                int id = enseignant?.Id ?? throw new DonneeInvalideException("Aucun enseignant à supprimer.");
                if (_enseignants.ObtenirParId(id) == null)
                {
                    throw new ElementIntrouvableException($"Aucun enseignant avec le numéro {id}.");
                }
                if (_matieres.Rechercher(m => m.EnseignantId == id).Any())
                {
                    throw new DonneeInvalideException(
                        "Impossible de supprimer cet enseignant : il donne encore une matière. " +
                        "Attribuez d'abord la matière à un autre enseignant.");
                }
                _enseignants.Supprimer(id);
                return new List<Enseignant>();
            }

            case Operation.Rechercher:
            {
                string texte = VerifierCritere(critere);
                List<Enseignant> resultats = _enseignants.Rechercher(e =>
                    Contient(e.Nom, texte) || Contient(e.Prenom, texte) || Contient(e.Specialite, texte));
                if (resultats.Count == 0)
                {
                    throw new ElementIntrouvableException($"Aucun enseignant trouvé pour « {texte} ».");
                }
                return resultats;
            }

            default:
                throw new DonneeInvalideException("Opération inconnue.");
        }
    }

    private static void ValiderEnseignant(Enseignant e)
    {
        if (string.IsNullOrWhiteSpace(e.Nom)) throw new DonneeInvalideException("Le nom est obligatoire.");
        if (string.IsNullOrWhiteSpace(e.Prenom)) throw new DonneeInvalideException("Le prénom est obligatoire.");
        if (e.Age < 18 || e.Age > 75) throw new DonneeInvalideException("L'âge d'un enseignant doit être compris entre 18 et 75 ans.");
        if (string.IsNullOrWhiteSpace(e.Specialite)) throw new DonneeInvalideException("La spécialité est obligatoire.");
    }

    // =====================================================================
    // 3. GESTION DES MATIÈRES
    // =====================================================================
    public List<Matiere> GererMatieres(Operation op, Matiere? matiere = null, string? critere = null)
    {
        switch (op)
        {
            case Operation.Lister:
                return _matieres.ObtenirTous().OrderBy(m => m.Nom).ToList();

            case Operation.Ajouter:
            {
                Matiere nouvelle = matiere ?? throw new DonneeInvalideException("Aucune matière à ajouter.");
                ValiderMatiere(nouvelle);
                if (_matieres.Rechercher(m => Egal(m.Nom, nouvelle.Nom)).Any())
                {
                    throw new DonneeInvalideException($"La matière {nouvelle.Nom} existe déjà.");
                }
                _matieres.Ajouter(nouvelle);
                return new List<Matiere> { nouvelle };
            }

            case Operation.Modifier:
            {
                Matiere modifiee = matiere ?? throw new DonneeInvalideException("Aucune matière à modifier.");
                if (_matieres.ObtenirParId(modifiee.Id) == null)
                {
                    throw new ElementIntrouvableException($"Aucune matière avec le numéro {modifiee.Id}.");
                }
                ValiderMatiere(modifiee);
                if (_matieres.Rechercher(m => m.Id != modifiee.Id && Egal(m.Nom, modifiee.Nom)).Any())
                {
                    throw new DonneeInvalideException($"La matière {modifiee.Nom} existe déjà.");
                }
                _matieres.Modifier(modifiee);
                return new List<Matiere> { modifiee };
            }

            case Operation.Supprimer:
            {
                int id = matiere?.Id ?? throw new DonneeInvalideException("Aucune matière à supprimer.");
                if (_matieres.ObtenirParId(id) == null)
                {
                    throw new ElementIntrouvableException($"Aucune matière avec le numéro {id}.");
                }
                // Supprimer une matière supprime aussi ses notes
                foreach (Note n in _notes.Rechercher(x => x.MatiereId == id))
                {
                    _notes.Supprimer(n.Id);
                }
                _matieres.Supprimer(id);
                return new List<Matiere>();
            }

            case Operation.Rechercher:
            {
                string texte = VerifierCritere(critere);
                List<Matiere> resultats = _matieres.Rechercher(m => Contient(m.Nom, texte));
                if (resultats.Count == 0)
                {
                    throw new ElementIntrouvableException($"Aucune matière trouvée pour « {texte} ».");
                }
                return resultats;
            }

            default:
                throw new DonneeInvalideException("Opération inconnue.");
        }
    }

    private void ValiderMatiere(Matiere m)
    {
        if (string.IsNullOrWhiteSpace(m.Nom)) throw new DonneeInvalideException("Le nom de la matière est obligatoire.");
        if (m.Coefficient < 1 || m.Coefficient > 10) throw new DonneeInvalideException("Le coefficient doit être compris entre 1 et 10.");
        if (_enseignants.ObtenirParId(m.EnseignantId) == null)
        {
            throw new ElementIntrouvableException($"Aucun enseignant avec le numéro {m.EnseignantId}.");
        }
    }

    // =====================================================================
    // 4. GESTION DES NOTES
    // =====================================================================
    public List<Note> GererNotes(Operation op, Note? note = null, string? critere = null)
    {
        switch (op)
        {
            case Operation.Lister:
                return _notes.ObtenirTous().OrderBy(n => n.EleveId).ThenBy(n => n.MatiereId).ToList();

            case Operation.Ajouter:
            {
                Note nouvelle = note ?? throw new DonneeInvalideException("Aucune note à ajouter.");
                ValiderNote(nouvelle);
                _notes.Ajouter(nouvelle);
                return new List<Note> { nouvelle };
            }

            case Operation.Modifier:
            {
                Note modifiee = note ?? throw new DonneeInvalideException("Aucune note à modifier.");
                if (_notes.ObtenirParId(modifiee.Id) == null)
                {
                    throw new ElementIntrouvableException($"Aucune note avec le numéro {modifiee.Id}.");
                }
                ValiderNote(modifiee);
                _notes.Modifier(modifiee);
                return new List<Note> { modifiee };
            }

            case Operation.Supprimer:
            {
                int id = note?.Id ?? throw new DonneeInvalideException("Aucune note à supprimer.");
                if (_notes.ObtenirParId(id) == null)
                {
                    throw new ElementIntrouvableException($"Aucune note avec le numéro {id}.");
                }
                _notes.Supprimer(id);
                return new List<Note>();
            }

            case Operation.Rechercher:
            {
                // On cherche les notes d'un élève (nom, prénom ou matricule) ou d'une matière (nom)
                string texte = VerifierCritere(critere);
                List<int> elevesTrouves = _eleves.Rechercher(e =>
                        Contient(e.Nom, texte) || Contient(e.Prenom, texte) || Contient(e.Matricule, texte))
                    .Select(e => e.Id).ToList();
                List<int> matieresTrouvees = _matieres.Rechercher(m => Contient(m.Nom, texte))
                    .Select(m => m.Id).ToList();

                List<Note> resultats = _notes.Rechercher(n =>
                    elevesTrouves.Contains(n.EleveId) || matieresTrouvees.Contains(n.MatiereId));
                if (resultats.Count == 0)
                {
                    throw new ElementIntrouvableException($"Aucune note trouvée pour « {texte} ».");
                }
                return resultats.OrderBy(n => n.EleveId).ThenBy(n => n.MatiereId).ToList();
            }

            default:
                throw new DonneeInvalideException("Opération inconnue.");
        }
    }

    private void ValiderNote(Note n)
    {
        if (n.Valeur < 0 || n.Valeur > 20) throw new DonneeInvalideException("La note doit être comprise entre 0 et 20.");
        if (_eleves.ObtenirParId(n.EleveId) == null)
        {
            throw new ElementIntrouvableException($"Aucun élève avec le numéro {n.EleveId}.");
        }
        if (_matieres.ObtenirParId(n.MatiereId) == null)
        {
            throw new ElementIntrouvableException($"Aucune matière avec le numéro {n.MatiereId}.");
        }
    }

    private static string VerifierCritere(string? critere)
    {
        string texte = (critere ?? string.Empty).Trim();
        if (texte.Length == 0)
        {
            throw new DonneeInvalideException("Le texte de recherche est vide.");
        }
        return texte;
    }
}