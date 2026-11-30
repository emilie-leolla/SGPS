using SGPS.Models;

namespace SGPS.Views;

/// <summary>Saisie et affichage des matières.</summary>
public class MatiereView
{
    public Matiere Saisir()
    {
        MenuView.AfficherTitre("NOUVELLE MATIÈRE");
        string nom = MenuView.LireTexte("Nom de la matière : ");
        int coefficient = MenuView.LireEntier("Coefficient (1 à 10) : ");
        int enseignantId = MenuView.LireEntier("Numéro de l'enseignant : ");
        return new Matiere(nom, coefficient, enseignantId);
    }

    public Matiere SaisirModification(Matiere actuelle)
    {
        MenuView.AfficherTitre("MODIFIER UNE MATIÈRE (Entrée = garder)");
        return new Matiere
        {
            Id = actuelle.Id,
            Nom = MenuView.LireTexteOuGarder("Nom", actuelle.Nom),
            Coefficient = MenuView.LireEntierOuGarder("Coefficient", actuelle.Coefficient),
            EnseignantId = MenuView.LireEntierOuGarder("Numéro de l'enseignant", actuelle.EnseignantId)
        };
    }

    public void AfficherListe(List<Matiere> matieres, List<Enseignant> enseignants)
    {
        MenuView.AfficherTitre("LISTE DES MATIÈRES");
        if (matieres.Count == 0)
        {
            Console.WriteLine("Aucune matière.");
            return;
        }
        Console.WriteLine($"{"N°",-5}{"Matière",-20}{"Coef.",-7}{"Enseignant",-30}");
        Console.WriteLine(new string('-', 62));
        foreach (Matiere m in matieres)
        {
            Enseignant? ens = enseignants.FirstOrDefault(e => e.Id == m.EnseignantId);
            string nomEnseignant = ens == null ? "(inconnu)" : $"{ens.Id} - {ens.NomComplet}";
            Console.WriteLine($"{m.Id,-5}{MenuView.Couper(m.Nom, 19),-20}{m.Coefficient,-7}{MenuView.Couper(nomEnseignant, 29),-30}");
        }
        Console.WriteLine($"{matieres.Count} matière(s).");
    }
}