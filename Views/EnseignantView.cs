using SGPS.Models;

namespace SGPS.Views;

/// <summary>Saisie et affichage des enseignants.</summary>
public class EnseignantView
{
    public Enseignant Saisir()
    {
        MenuView.AfficherTitre("NOUVEL ENSEIGNANT");
        string nom = MenuView.LireTexte("Nom : ").ToUpper();
        string prenom = MenuView.LireTexte("Prénom : ");
        int age = MenuView.LireEntier("Âge : ");
        string specialite = MenuView.LireTexte("Spécialité : ");
        string telephone = MenuView.LireTexte("Téléphone : ");
        return new Enseignant(nom, prenom, age, specialite, telephone);
    }

    public Enseignant SaisirModification(Enseignant actuel)
    {
        MenuView.AfficherTitre("MODIFIER UN ENSEIGNANT (Entrée = garder)");
        return new Enseignant
        {
            Id = actuel.Id,
            Nom = MenuView.LireTexteOuGarder("Nom", actuel.Nom).ToUpper(),
            Prenom = MenuView.LireTexteOuGarder("Prénom", actuel.Prenom),
            Age = MenuView.LireEntierOuGarder("Âge", actuel.Age),
            Specialite = MenuView.LireTexteOuGarder("Spécialité", actuel.Specialite),
            Telephone = MenuView.LireTexteOuGarder("Téléphone", actuel.Telephone)
        };
    }

    public void AfficherListe(List<Enseignant> enseignants)
    {
        MenuView.AfficherTitre("LISTE DES ENSEIGNANTS");
        if (enseignants.Count == 0)
        {
            Console.WriteLine("Aucun enseignant.");
            return;
        }
        Console.WriteLine($"{"N°",-5}{"Nom",-16}{"Prénom",-16}{"Âge",-6}{"Spécialité",-16}{"Téléphone",-12}");
        Console.WriteLine(new string('-', 71));
        foreach (Enseignant e in enseignants)
        {
            Console.WriteLine($"{e.Id,-5}{MenuView.Couper(e.Nom, 15),-16}{MenuView.Couper(e.Prenom, 15),-16}{e.Age,-6}{MenuView.Couper(e.Specialite, 15),-16}{e.Telephone,-12}");
        }
        Console.WriteLine($"{enseignants.Count} enseignant(s).");
    }
}