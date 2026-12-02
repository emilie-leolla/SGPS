using SGPS.Models;

namespace SGPS.Services
{
    // Partie « calculs » du Service : à compléter par FONDJO et TCHOUAMO
    public partial class ServiceImpl
    {
        public double CalculerTauxReussite()
        {
            throw new NotImplementedException();
        }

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