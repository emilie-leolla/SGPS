using SGPS.Models;

namespace SGPS.Views;

/// <summary>Affichage des résultats des menus 5 à 8.</summary>
public class StatistiqueView
{
    private static string Format(double valeur) => valeur.ToString("0.00", MenuView.Fr);

    public void AfficherTaux(double taux)
    {
        MenuView.AfficherTitre("TAUX DE RÉUSSITE");
        Console.WriteLine($"Taux de réussite de l'établissement : {Format(taux)} %");
        Console.WriteLine("(élèves ayant au moins 10/20 de moyenne générale)");
    }

    public void AfficherMoyenne(string libelle, double valeur, string unite = "/20")
    {
        MenuView.AfficherTitre("RÉSULTAT");
        Console.WriteLine($"{libelle} : {Format(valeur)} {unite}");
    }

    public void AfficherBoursiers(List<(Eleve Eleve, double Moyenne)> boursiers)
    {
        MenuView.AfficherTitre("ÉLÈVES ÉLIGIBLES À LA BOURSE");
        if (boursiers.Count == 0)
        {
            Console.WriteLine("Aucun élève n'a 15/20 de moyenne ou plus.");
            return;
        }
        int rang = 1;
        foreach (var (eleve, moyenne) in boursiers)
        {
            Console.WriteLine($"{rang + ".",-4}{MenuView.Couper(eleve.NomComplet, 27),-28}{MenuView.Couper(eleve.Classe, 9),-10}{Format(moyenne)}");
            rang++;
        }
    }

    public void AfficherEnseignantsAPrimer(List<(Enseignant Enseignant, double Moyenne)> enseignants,
                                           List<Matiere> matieres)
    {
        MenuView.AfficherTitre("ENSEIGNANTS ÉLIGIBLES À LA PRIME");
        if (enseignants.Count == 0)
        {
            Console.WriteLine("Aucun enseignant n'atteint 15/20 de moyenne.");
            return;
        }
        int rang = 1;
        foreach (var (enseignant, moyenne) in enseignants)
        {
            string sesMatieres = string.Join(", ", matieres
                .Where(m => m.EnseignantId == enseignant.Id)
                .Select(m => m.Nom));
            Console.WriteLine($"{rang + ".",-4}{MenuView.Couper(enseignant.NomComplet, 27),-28}{MenuView.Couper(sesMatieres, 24),-25}{Format(moyenne)}");
            rang++;
        }
    }
}