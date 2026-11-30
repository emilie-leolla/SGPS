using SGPS.Models;

namespace SGPS.Views;

/// <summary>Saisie et affichage des élèves.</summary>
public class EleveView
{
    public Eleve Saisir()
    {
        MenuView.AfficherTitre("NOUVEL ÉLÈVE");
        string nom = MenuView.LireTexte("Nom : ").ToUpper();
        string prenom = MenuView.LireTexte("Prénom : ");
        int age = MenuView.LireEntier("Âge : ");
        string matricule = MenuView.LireTexte("Matricule : ").ToUpper();
        string classe = MenuView.LireTexte("Classe (ex. Tle C) : ");
        return new Eleve(nom, prenom, age, matricule, classe);
    }

    /// <summary>Renvoie une copie modifiée : l'élève d'origine n'est pas touché avant validation.</summary>
    public Eleve SaisirModification(Eleve actuel)
    {
        MenuView.AfficherTitre("MODIFIER UN ÉLÈVE (Entrée = garder)");
        return new Eleve
        {
            Id = actuel.Id,
            Nom = MenuView.LireTexteOuGarder("Nom", actuel.Nom).ToUpper(),
            Prenom = MenuView.LireTexteOuGarder("Prénom", actuel.Prenom),
            Age = MenuView.LireEntierOuGarder("Âge", actuel.Age),
            Matricule = MenuView.LireTexteOuGarder("Matricule", actuel.Matricule).ToUpper(),
            Classe = MenuView.LireTexteOuGarder("Classe", actuel.Classe)
        };
    }

    public void AfficherListe(List<Eleve> eleves)
    {
        MenuView.AfficherTitre("LISTE DES ÉLÈVES");
        if (eleves.Count == 0)
        {
            Console.WriteLine("Aucun élève.");
            return;
        }
        Console.WriteLine($"{"N°",-5}{"Nom",-16}{"Prénom",-16}{"Âge",-6}{"Classe",-10}{"Matricule",-10}");
        Console.WriteLine(new string('-', 63));
        foreach (Eleve e in eleves)
        {
            Console.WriteLine($"{e.Id,-5}{MenuView.Couper(e.Nom, 15),-16}{MenuView.Couper(e.Prenom, 15),-16}{e.Age,-6}{MenuView.Couper(e.Classe, 9),-10}{e.Matricule,-10}");
        }
        Console.WriteLine($"{eleves.Count} élève(s).");
    }
}