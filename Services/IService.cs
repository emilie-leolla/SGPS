using SGPS.Models;

namespace SGPS.Services
{
    // Le contrat du Service : les 8 méthodes demandées
    public interface IService
    {
        List<Eleve> GererEleves(Operation op, Eleve? eleve = null, string? critere = null);
        List<Enseignant> GererEnseignants(Operation op, Enseignant? enseignant = null, string? critere = null);
        List<Matiere> GererMatieres(Operation op, Matiere? matiere = null, string? critere = null);
        List<Note> GererNotes(Operation op, Note? note = null, string? critere = null);

        double CalculerTauxReussite();
        double CalculerMoyennes(TypeMoyenne type, string? cible = null);
        List<(Enseignant Enseignant, double Moyenne)> ObtenirEnseignantsAPrimer();
        List<(Eleve Eleve, double Moyenne)> ObtenirElevesBoursiers();
    }
}