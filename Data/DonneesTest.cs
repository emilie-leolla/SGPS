using SGPS.Models;
using SGPS.Services;

namespace SGPS.Data;

/// <summary>
/// Données de démonstration chargées au démarrage, pour que l'application ne soit pas vide.
/// Elles passent par le Service, donc les règles de gestion sont respectées.
/// </summary>
public static class DonneesTest
{
    public static void Charger(IService service)
    {
        // ----- 4 enseignants (numéros 1 à 4) -----
        service.GererEnseignants(Operation.Ajouter, new Enseignant("ESSOMBA", "Paul", 42, "Mathématiques", "690112233"));
        service.GererEnseignants(Operation.Ajouter, new Enseignant("NJIKAM", "Aline", 38, "Physique", "677445566"));
        service.GererEnseignants(Operation.Ajouter, new Enseignant("MBARGA", "Rose", 45, "Français", "699778899"));
        service.GererEnseignants(Operation.Ajouter, new Enseignant("TCHAMBA", "Eric", 35, "Anglais", "655001122"));

        // ----- 5 matières (numéros 1 à 5) -----
        service.GererMatieres(Operation.Ajouter, new Matiere("Mathématiques", 4, 1));
        service.GererMatieres(Operation.Ajouter, new Matiere("Physique", 3, 2));
        service.GererMatieres(Operation.Ajouter, new Matiere("Français", 3, 3));
        service.GererMatieres(Operation.Ajouter, new Matiere("Anglais", 2, 4));
        service.GererMatieres(Operation.Ajouter, new Matiere("Informatique", 2, 1));

        // ----- 10 élèves (numéros 1 à 10) -----
        var eleves = new List<Eleve>
        {
            new("NGO", "Marie", 16, "E001", "Tle C"),
            new("FOUDA", "Paul", 17, "E002", "Tle C"),
            new("ATANGANA", "Lise", 16, "E003", "Tle C"),
            new("MVOGO", "Jean", 18, "E004", "Tle C"),
            new("EYENGA", "Carine", 17, "E005", "1re D"),
            new("OWONA", "Brice", 16, "E006", "1re D"),
            new("NANA", "Steve", 17, "E007", "1re D"),
            new("KAMGA", "Diane", 15, "E008", "2nde A"),
            new("ABENA", "Yves", 16, "E009", "2nde A"),
            new("MBALLA", "Sandrine", 15, "E010", "2nde A")
        };
        foreach (Eleve e in eleves)
        {
            service.GererEleves(Operation.Ajouter, e);
        }

        // ----- Notes : une ligne par élève, une colonne par matière -----
        //            Maths  Physique  Français  Anglais  Informatique
        double[][] notes =
        {
            new double[] { 18, 17, 16, 18, 18 },   // NGO Marie       -> boursière
            new double[] { 17, 16, 15, 17, 17 },   // FOUDA Paul      -> boursier
            new double[] { 15, 16, 14, 17, 17 },   // ATANGANA Lise   -> boursière
            new double[] {  8,  9, 10, 12,  9 },   // MVOGO Jean      -> sous la moyenne
            new double[] { 12, 13, 14, 15, 15 },   // EYENGA Carine
            new double[] { 14, 12, 13, 16, 14 },   // OWONA Brice
            new double[] {  9, 10, 11, 14, 10 },   // NANA Steve
            new double[] { 13, 14, 15, 17, 15 },   // KAMGA Diane
            new double[] { 11, 10, 12, 15, 11 },   // ABENA Yves
            new double[] { 16, 15, 17, 19, 16 }    // MBALLA Sandrine -> boursière
        };

        for (int i = 0; i < notes.Length; i++)
        {
            for (int j = 0; j < notes[i].Length; j++)
            {
                int eleveId = i + 1;
                int matiereId = j + 1;
                service.GererNotes(Operation.Ajouter, new Note(notes[i][j], eleveId, matiereId));
            }
        }
    }
}