using System.Globalization;

namespace SGPS.Views;

/// <summary>
/// Affiche les menus et contient les outils de saisie sécurisée.
/// Classe sans interface, comme demandé par le professeur.
/// </summary>
public class MenuView
{
    public static readonly CultureInfo Fr = new("fr-FR");

    // =====================================================================
    // Menus
    // =====================================================================
    public int AfficherMenuPrincipal()
    {
        Effacer();
        Console.WriteLine("========================================");
        Console.WriteLine("       SGPS - GESTION SCOLAIRE");
        Console.WriteLine("========================================");
        Console.WriteLine(" 1. Gestion des élèves");
        Console.WriteLine(" 2. Gestion des enseignants");
        Console.WriteLine(" 3. Gestion des matières");
        Console.WriteLine(" 4. Gestion des notes");
        Console.WriteLine(" 5. Taux de réussite");
        Console.WriteLine(" 6. Moyennes");
        Console.WriteLine(" 7. Enseignants éligibles à la prime");
        Console.WriteLine(" 8. Élèves éligibles à la bourse");
        Console.WriteLine(" 0. Quitter");
        Console.WriteLine("========================================");
        return LireEntier("Votre choix : ");
    }

    public int AfficherSousMenuGestion(string titre)
    {
        Effacer();
        AfficherTitre(titre);
        Console.WriteLine(" 1. Ajouter");
        Console.WriteLine(" 2. Afficher");
        Console.WriteLine(" 3. Rechercher");
        Console.WriteLine(" 4. Modifier");
        Console.WriteLine(" 5. Supprimer");
        Console.WriteLine(" 0. Retour");
        return LireEntier("Votre choix : ");
    }

    public int AfficherSousMenuMoyennes()
    {
        Effacer();
        AfficherTitre("MOYENNES");
        Console.WriteLine(" 1. Moyenne générale de l'établissement");
        Console.WriteLine(" 2. Moyenne générale d'une classe");
        Console.WriteLine(" 3. Moyenne générale d'un élève");
        Console.WriteLine(" 4. Moyenne d'une matière");
        Console.WriteLine(" 5. Âge moyen d'une classe");
        Console.WriteLine(" 0. Retour");
        return LireEntier("Votre choix : ");
    }

    // =====================================================================
    // Outils d'affichage
    // =====================================================================
    /// <summary>Efface l'écran (sans planter si la console ne le permet pas).</summary>
    public static void Effacer()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            Console.WriteLine();
        }
    }

    public static void AfficherTitre(string titre)
    {
        Console.WriteLine();
        Console.WriteLine($"----- {titre} -----");
    }

    public static void AfficherSucces(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void AfficherErreur(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Erreur : " + message);
        Console.ResetColor();
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Appuyez sur Entrée pour continuer...");
        Console.ReadLine();
    }

    // =====================================================================
    // Outils de saisie sécurisée (l'application ne plante jamais)
    // =====================================================================
    public static string LireTexte(string question)
    {
        Console.Write(question);
        return (Console.ReadLine() ?? string.Empty).Trim();
    }

    public static int LireEntier(string question)
    {
        while (true)
        {
            Console.Write(question);
            string saisie = Console.ReadLine() ?? string.Empty;
            if (int.TryParse(saisie.Trim(), out int valeur))
            {
                return valeur;
            }
            AfficherErreur("Veuillez entrer un nombre.");
        }
    }

    public static double LireDecimal(string question)
    {
        while (true)
        {
            Console.Write(question);
            string saisie = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');
            if (double.TryParse(saisie, NumberStyles.Float, CultureInfo.InvariantCulture, out double valeur))
            {
                return valeur;
            }
            AfficherErreur("Veuillez entrer un nombre (exemple : 14,5).");
        }
    }

    /// <summary>Pour les modifications : Entrée vide = on garde l'ancienne valeur.</summary>
    public static string LireTexteOuGarder(string question, string valeurActuelle)
    {
        string saisie = LireTexte($"{question} [{valeurActuelle}] : ");
        return saisie.Length == 0 ? valeurActuelle : saisie;
    }

    public static int LireEntierOuGarder(string question, int valeurActuelle)
    {
        while (true)
        {
            string saisie = LireTexte($"{question} [{valeurActuelle}] : ");
            if (saisie.Length == 0)
            {
                return valeurActuelle;
            }
            if (int.TryParse(saisie, out int valeur))
            {
                return valeur;
            }
            AfficherErreur("Veuillez entrer un nombre.");
        }
    }

    public static double LireDecimalOuGarder(string question, double valeurActuelle)
    {
        while (true)
        {
            string saisie = LireTexte($"{question} [{valeurActuelle.ToString("0.##", Fr)}] : ").Replace(',', '.');
            if (saisie.Length == 0)
            {
                return valeurActuelle;
            }
            if (double.TryParse(saisie, NumberStyles.Float, CultureInfo.InvariantCulture, out double valeur))
            {
                return valeur;
            }
            AfficherErreur("Veuillez entrer un nombre (exemple : 14,5).");
        }
    }

    /// <summary>Coupe un texte trop long pour garder les colonnes alignées.</summary>
    public static string Couper(string texte, int longueur)
    {
        return texte.Length <= longueur ? texte : texte.Substring(0, longueur - 1) + ".";
    }
}