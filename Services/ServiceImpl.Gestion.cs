using SGPS.Exceptions;
using SGPS.Models;

namespace SGPS.Services
{
    // Partie « gestion » du Service : élèves, enseignants, matières et notes
    public partial class ServiceImpl
    {
        // ---------- ÉLÈVES ----------
        public List<Eleve> GererEleves(Operation op, Eleve? eleve = null, string? critere = null)
        {
            switch (op)
            {
                case Operation.Lister:
                {
                    return _eleves.ObtenirTous()
                                  .OrderBy(e => e.Nom)
                                  .ThenBy(e => e.Prenom)
                                  .ToList();
                }
                case Operation.Ajouter:
                {
                    Eleve e = Obligatoire(eleve, "élève");
                    ValiderEleve(e);
                    if (_eleves.ObtenirTous().Any(x => Egal(x.Matricule, e.Matricule)))
                        throw new DonneeInvalideException($"Le matricule {e.Matricule} existe déjà.");
                    _eleves.Ajouter(e);
                    return new List<Eleve> { e };
                }
                case Operation.Modifier:
                {
                    Eleve e = Obligatoire(eleve, "élève");
                    TrouverEleve(e.Id);
                    ValiderEleve(e);
                    if (_eleves.ObtenirTous().Any(x => x.Id != e.Id && Egal(x.Matricule, e.Matricule)))
                        throw new DonneeInvalideException($"Le matricule {e.Matricule} existe déjà.");
                    _eleves.Modifier(e);
                    return new List<Eleve> { e };
                }
                case Operation.Supprimer:
                {
                    Eleve e = TrouverEleve(Obligatoire(eleve, "élève").Id);
                    // Supprimer un élève supprime aussi ses notes
                    foreach (Note n in _notes.Rechercher(x => x.EleveId == e.Id))
                        _notes.Supprimer(n.Id);
                    _eleves.Supprimer(e.Id);
                    return new List<Eleve> { e };
                }
                case Operation.Rechercher:
                {
                    VerifierCritere(critere);
                    string t = critere!;
                    List<Eleve> resultat = _eleves.Rechercher(x =>
                        Contient(x.Nom, t) || Contient(x.Prenom, t) ||
                        Contient(x.Matricule, t) || Contient(x.Classe, t));
                    if (resultat.Count == 0)
                        throw new ElementIntrouvableException($"Aucun élève ne correspond à « {t} ».");
                    return resultat;
                }
                default:
                    throw new DonneeInvalideException("Opération inconnue.");
            }
        }

        private Eleve TrouverEleve(int id)
        {
            return _eleves.ObtenirParId(id)
                   ?? throw new ElementIntrouvableException($"Aucun élève avec le numéro {id}.");
        }

        private static void ValiderEleve(Eleve e)
        {
            if (string.IsNullOrWhiteSpace(e.Nom))
                throw new DonneeInvalideException("Le nom de l'élève est obligatoire.");
            if (string.IsNullOrWhiteSpace(e.Prenom))
                throw new DonneeInvalideException("Le prénom de l'élève est obligatoire.");
            if (string.IsNullOrWhiteSpace(e.Matricule))
                throw new DonneeInvalideException("Le matricule est obligatoire.");
            if (string.IsNullOrWhiteSpace(e.Classe))
                throw new DonneeInvalideException("La classe est obligatoire.");
            if (e.Age < 3 || e.Age > 30)
                throw new DonneeInvalideException("L'âge d'un élève doit être entre 3 et 30 ans.");
        }

        // ---------- ENSEIGNANTS ----------
        public List<Enseignant> GererEnseignants(Operation op, Enseignant? enseignant = null, string? critere = null)
        {
            switch (op)
            {
                case Operation.Lister:
                {
                    return _enseignants.ObtenirTous()
                                       .OrderBy(e => e.Nom)
                                       .ThenBy(e => e.Prenom)
                                       .ToList();
                }
                case Operation.Ajouter:
                {
                    Enseignant e = Obligatoire(enseignant, "enseignant");
                    ValiderEnseignant(e);
                    _enseignants.Ajouter(e);
                    return new List<Enseignant> { e };
                }
                case Operation.Modifier:
                {
                    Enseignant e = Obligatoire(enseignant, "enseignant");
                    TrouverEnseignant(e.Id);
                    ValiderEnseignant(e);
                    _enseignants.Modifier(e);
                    return new List<Enseignant> { e };
                }
                case Operation.Supprimer:
                {
                    Enseignant e = TrouverEnseignant(Obligatoire(enseignant, "enseignant").Id);
                    // On ne supprime pas un enseignant qui enseigne encore une matière
                    if (_matieres.Rechercher(m => m.EnseignantId == e.Id).Count > 0)
                        throw new DonneeInvalideException(
                            "Cet enseignant a encore une matière. Changez d'abord l'enseignant de cette matière.");
                    _enseignants.Supprimer(e.Id);
                    return new List<Enseignant> { e };
                }
                case Operation.Rechercher:
                {
                    VerifierCritere(critere);
                    string t = critere!;
                    List<Enseignant> resultat = _enseignants.Rechercher(x =>
                        Contient(x.Nom, t) || Contient(x.Prenom, t) || Contient(x.Specialite, t));
                    if (resultat.Count == 0)
                        throw new ElementIntrouvableException($"Aucun enseignant ne correspond à « {t} ».");
                    return resultat;
                }
                default:
                    throw new DonneeInvalideException("Opération inconnue.");
            }
        }

        private Enseignant TrouverEnseignant(int id)
        {
            return _enseignants.ObtenirParId(id)
                   ?? throw new ElementIntrouvableException($"Aucun enseignant avec le numéro {id}.");
        }

        private static void ValiderEnseignant(Enseignant e)
        {
            if (string.IsNullOrWhiteSpace(e.Nom))
                throw new DonneeInvalideException("Le nom de l'enseignant est obligatoire.");
            if (string.IsNullOrWhiteSpace(e.Prenom))
                throw new DonneeInvalideException("Le prénom de l'enseignant est obligatoire.");
            if (string.IsNullOrWhiteSpace(e.Specialite))
                throw new DonneeInvalideException("La spécialité est obligatoire.");
            if (e.Age < 18 || e.Age > 75)
                throw new DonneeInvalideException("L'âge d'un enseignant doit être entre 18 et 75 ans.");
        }

        // ---------- MATIÈRES ----------
        public List<Matiere> GererMatieres(Operation op, Matiere? matiere = null, string? critere = null)
        {
            switch (op)
            {
                case Operation.Lister:
                {
                    return _matieres.ObtenirTous().OrderBy(m => m.Nom).ToList();
                }
                case Operation.Ajouter:
                {
                    Matiere m = Obligatoire(matiere, "matière");
                    ValiderMatiere(m);
                    if (_matieres.ObtenirTous().Any(x => Egal(x.Nom, m.Nom)))
                        throw new DonneeInvalideException($"La matière {m.Nom} existe déjà.");
                    _matieres.Ajouter(m);
                    return new List<Matiere> { m };
                }
                case Operation.Modifier:
                {
                    Matiere m = Obligatoire(matiere, "matière");
                    TrouverMatiere(m.Id);
                    ValiderMatiere(m);
                    if (_matieres.ObtenirTous().Any(x => x.Id != m.Id && Egal(x.Nom, m.Nom)))
                        throw new DonneeInvalideException($"La matière {m.Nom} existe déjà.");
                    _matieres.Modifier(m);
                    return new List<Matiere> { m };
                }
                case Operation.Supprimer:
                {
                    Matiere m = TrouverMatiere(Obligatoire(matiere, "matière").Id);
                    // Supprimer une matière supprime aussi ses notes
                    foreach (Note n in _notes.Rechercher(x => x.MatiereId == m.Id))
                        _notes.Supprimer(n.Id);
                    _matieres.Supprimer(m.Id);
                    return new List<Matiere> { m };
                }
                case Operation.Rechercher:
                {
                    VerifierCritere(critere);
                    string t = critere!;
                    List<Matiere> resultat = _matieres.Rechercher(x => Contient(x.Nom, t));
                    if (resultat.Count == 0)
                        throw new ElementIntrouvableException($"Aucune matière ne correspond à « {t} ».");
                    return resultat;
                }
                default:
                    throw new DonneeInvalideException("Opération inconnue.");
            }
        }

        private Matiere TrouverMatiere(int id)
        {
            return _matieres.ObtenirParId(id)
                   ?? throw new ElementIntrouvableException($"Aucune matière avec le numéro {id}.");
        }

        private void ValiderMatiere(Matiere m)
        {
            if (string.IsNullOrWhiteSpace(m.Nom))
                throw new DonneeInvalideException("Le nom de la matière est obligatoire.");
            if (m.Coefficient < 1 || m.Coefficient > 10)
                throw new DonneeInvalideException("Le coefficient doit être entre 1 et 10.");
            if (_enseignants.ObtenirParId(m.EnseignantId) == null)
                throw new ElementIntrouvableException($"Aucun enseignant avec le numéro {m.EnseignantId}.");
        }

        // ---------- NOTES ----------
        public List<Note> GererNotes(Operation op, Note? note = null, string? critere = null)
        {
            switch (op)
            {
                case Operation.Lister:
                {
                    return _notes.ObtenirTous()
                                 .OrderBy(n => n.EleveId)
                                 .ThenBy(n => n.MatiereId)
                                 .ToList();
                }
                case Operation.Ajouter:
                {
                    Note n = Obligatoire(note, "note");
                    ValiderNote(n);
                    _notes.Ajouter(n);
                    return new List<Note> { n };
                }
                case Operation.Modifier:
                {
                    Note n = Obligatoire(note, "note");
                    TrouverNote(n.Id);
                    ValiderNote(n);
                    _notes.Modifier(n);
                    return new List<Note> { n };
                }
                case Operation.Supprimer:
                {
                    Note n = TrouverNote(Obligatoire(note, "note").Id);
                    _notes.Supprimer(n.Id);
                    return new List<Note> { n };
                }
                case Operation.Rechercher:
                {
                    // Recherche par élève (nom, prénom, matricule) ou par nom de matière
                    VerifierCritere(critere);
                    string t = critere!;
                    List<int> idsEleves = _eleves.Rechercher(x =>
                            Contient(x.Nom, t) || Contient(x.Prenom, t) || Contient(x.Matricule, t))
                        .Select(x => x.Id)
                        .ToList();
                    List<int> idsMatieres = _matieres.Rechercher(x => Contient(x.Nom, t))
                        .Select(x => x.Id)
                        .ToList();
                    List<Note> resultat = _notes.Rechercher(x =>
                        idsEleves.Contains(x.EleveId) || idsMatieres.Contains(x.MatiereId));
                    if (resultat.Count == 0)
                        throw new ElementIntrouvableException($"Aucune note ne correspond à « {t} ».");
                    return resultat;
                }
                default:
                    throw new DonneeInvalideException("Opération inconnue.");
            }
        }

        private Note TrouverNote(int id)
        {
            return _notes.ObtenirParId(id)
                   ?? throw new ElementIntrouvableException($"Aucune note avec le numéro {id}.");
        }

        private void ValiderNote(Note n)
        {
            if (n.Valeur < 0 || n.Valeur > 20)
                throw new DonneeInvalideException("La note doit être entre 0 et 20.");
            if (_eleves.ObtenirParId(n.EleveId) == null)
                throw new ElementIntrouvableException($"Aucun élève avec le numéro {n.EleveId}.");
            if (_matieres.ObtenirParId(n.MatiereId) == null)
                throw new ElementIntrouvableException($"Aucune matière avec le numéro {n.MatiereId}.");
        }
    }
}