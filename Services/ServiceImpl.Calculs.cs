using SGPS.Exceptions;
using SGPS.Models;

namespace SGPS.Services
{
    // Partie « calculs » du Service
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

        // ---------- À FAIRE DANS LES BRANCHES SUIVANTES ----------
        public double CalculerMoyennes(TypeMoyenne type, string? cible = null)
        {
            throw new NotImplementedException();
        }

        public List<(Enseignant Enseignant, double Moyenne)> ObtenirEnseignantsAPrimer()
        {
            throw new NotImplementedException();
        }

        public List<(Eleve Eleve, double Moyenne)> ObtenirElevesBoursiers()
        {
            throw new NotImplementedException();
        }
    }
}