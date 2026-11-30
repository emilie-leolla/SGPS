using SGPS.Models;

namespace SGPS.Services;

/// <summary>
/// Les 8 méthodes principales du cahier des charges, une par entrée du menu.
/// </summary>
public interface IService
{
    // Menus 1 à 4 : gestion
    List<Eleve> GererEleves(Operation op, Eleve? eleve = null, string? critere = null);
    List<Enseignant> GererEnseignants(Operation op, Enseignant? enseignant = null, string? critere = null);
    List<Matiere> GererMatieres(Operation op, Matiere? matiere = null, string? critere = null);
    List<Note> GererNotes(Operation op, Note? note = null, string? critere = null);

    // Menus 5 à 8 : calculs
    double CalculerTauxReussite();
    double CalculerMoyennes(TypeMoyenne type, string? cible = null);
    List<(Enseignant Enseignant, double Moyenne)> ObtenirEnseignantsAPrimer();
    List<(Eleve Eleve, double Moyenne)> ObtenirElevesBoursiers();
}