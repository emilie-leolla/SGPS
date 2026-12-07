using SGPS.Exceptions;
using SGPS.Models;

namespace SGPS.Services
{
    // Partie « calculs » du Service : moyennes, taux de réussite, boursiers, primes
    public partial class ServiceImpl
    {
        // ---------- MOYENNE D'UN ÉLÈVE (feat/moyenne-eleve) ----------
        // Moyenne = somme(note × coefficient) / somme(coefficients)
        private double MoyenneEleve(int eleveId)
        {
            Eleve eleve = _eleves.ObtenirParId(eleveId)
                          ?? throw new ElementIntrouvableException($"Aucun élève avec le numéro {eleveId}.");

            // On garde seulement les notes dont la matière existe encore
            var lignes = _notes.Rechercher(n => n.EleveId == eleveId)
                               .Select(n => new { n.Valeur, Matiere = _matieres.ObtenirParId(n.MatiereId) })
                               .Where(x => x.Matiere != null)
                               .ToList();

            if (lignes.Count == 0)
                throw new ElementIntrouvableException(
                    $"L'élève {eleve.Nom} {eleve.Prenom} n'a aucune note : pas de moyenne.");

            double sommeCoefficients = lignes.Sum(x => (double)x.Matiere!.Coefficient);
            if (sommeCoefficients <= 0)
                throw new DonneeInvalideException("La somme des coefficients est nulle.");

            return lignes.Sum(x => x.Valeur * x.Matiere!.Coefficient) / sommeCoefficients;
        }

        // Les élèves qui ont au moins une note (les autres n'ont pas de moyenne)
        private List<Eleve> ElevesAvecNotes()
        {
            return _eleves.Rechercher(e => _notes.Rechercher(n => n.EleveId == e.Id).Count > 0);
        }

        // ---------- TAUX DE RÉUSSITE (feat/taux-reussite) ----------
        public double CalculerTauxReussite()
        {
            List<Eleve> avecNotes = ElevesAvecNotes();
            if (avecNotes.Count == 0)
                throw new ElementIntrouvableException("Aucun élève n'a de note : impossible de calculer le taux de réussite.");

            int reussis = avecNotes.Count(e => MoyenneEleve(e.Id) >= SeuilReussite);
            return reussis * 100.0 / avecNotes.Count;
        }

        // ---------- MOYENNES ET STATISTIQUES (feat/statistiques) ----------
        public double CalculerMoyennes(TypeMoyenne type, string? cible = null)
        {
            switch (type)
            {
                case TypeMoyenne.Etablissement:
                {
                    // Moyenne des moyennes de tous les élèves qui ont des notes
                    List<Eleve> avecNotes = ElevesAvecNotes();
                    if (avecNotes.Count == 0)
                        throw new ElementIntrouvableException("Aucune note dans l'établissement.");
                    return avecNotes.Average(e => MoyenneEleve(e.Id));
                }
                case TypeMoyenne.Classe:
                {
                    VerifierCritere(cible);
                    string classe = cible!;
                    List<Eleve> eleves = ElevesAvecNotes().Where(e => Egal(e.Classe, classe)).ToList();
                    if (eleves.Count == 0)
                        throw new ElementIntrouvableException($"Aucune note pour la classe « {classe} ».");
                    return eleves.Average(e => MoyenneEleve(e.Id));
                }
                case TypeMoyenne.Eleve:
                {
                    VerifierCritere(cible);
                    string t = cible!;
                    // Matricule exact d'abord, sinon un nom qui ne correspond qu'à un seul élève
                    List<Eleve> trouves = _eleves.Rechercher(e => Egal(e.Matricule, t));
                    if (trouves.Count == 0)
                        trouves = _eleves.Rechercher(e => Contient(e.Nom, t) || Contient(e.Prenom, t));
                    if (trouves.Count == 0)
                        throw new ElementIntrouvableException($"Aucun élève ne correspond à « {t} ».");
                    if (trouves.Count > 1)
                        throw new DonneeInvalideException($"Plusieurs élèves correspondent à « {t} » : utilisez le matricule.");
                    return MoyenneEleve(trouves[0].Id);
                }
                case TypeMoyenne.Matiere:
                {
                    VerifierCritere(cible);
                    string t = cible!;
                    Matiere matiere = _matieres.Rechercher(m => Egal(m.Nom, t)).FirstOrDefault()
                                      ?? throw new ElementIntrouvableException($"Aucune matière ne s'appelle « {t} ».");
                    List<Note> notes = _notes.Rechercher(n => n.MatiereId == matiere.Id);
                    if (notes.Count == 0)
                        throw new ElementIntrouvableException($"Aucune note en {matiere.Nom}.");
                    return notes.Average(n => n.Valeur);
                }
                case TypeMoyenne.AgeParClasse:
                {
                    VerifierCritere(cible);
                    string classe = cible!;
                    List<Eleve> eleves = _eleves.Rechercher(e => Egal(e.Classe, classe));
                    if (eleves.Count == 0)
                        throw new ElementIntrouvableException($"Aucun élève dans la classe « {classe} ».");
                    return eleves.Average(e => (double)e.Age);
                }
                default:
                    throw new DonneeInvalideException("Type de moyenne inconnu.");
            }
        }

        // ---------- ÉLÈVES BOURSIERS (feat/boursiers) ----------
        public List<(Eleve Eleve, double Moyenne)> ObtenirElevesBoursiers()
        {
            return ElevesAvecNotes()
                   .Select(e => (Eleve: e, Moyenne: MoyenneEleve(e.Id)))
                   .Where(x => x.Moyenne >= SeuilBourse)
                   .OrderByDescending(x => x.Moyenne)
                   .ToList();
        }

        // ---------- ENSEIGNANTS À PRIMER (feat/enseignants-primes) ----------
        public List<(Enseignant Enseignant, double Moyenne)> ObtenirEnseignantsAPrimer()
        {
            var resultat = new List<(Enseignant Enseignant, double Moyenne)>();

            foreach (Enseignant ens in _enseignants.ObtenirTous())
            {
                // Toutes les notes obtenues dans les matières de cet enseignant
                List<int> idsMatieres = _matieres.Rechercher(m => m.EnseignantId == ens.Id)
                                                 .Select(m => m.Id)
                                                 .ToList();
                List<Note> notes = _notes.Rechercher(n => idsMatieres.Contains(n.MatiereId));

                if (notes.Count == 0)
                    continue; // sans note : n'apparaît pas

                double moyenne = notes.Average(n => n.Valeur);
                if (moyenne >= SeuilPrime)
                    resultat.Add((ens, moyenne));
            }

            return resultat.OrderByDescending(x => x.Moyenne).ToList();
        }
    }
}