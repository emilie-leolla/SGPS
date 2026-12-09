using System;

namespace SGPS.Views
{
    public class MenuView
    {
        // Affiche le menu principal de l'application

        public void AfficherMenuPrincipal()

        {

            Console.WriteLine("========================================");
            Console.WriteLine("       SGPS - GESTION SCOLAIRE");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Gestion des élèves");
            Console.WriteLine("2. Gestion des enseignants");
            Console.WriteLine("3. Gestion des matières");
            Console.WriteLine("4. Gestion des notes");
            Console.WriteLine("5. Taux de réussite");
            Console.WriteLine("6. Moyennes");
            Console.WriteLine("7. Enseignants éligibles à la prime");
            Console.WriteLine("8. Élèves éligibles à la bourse");
            Console.WriteLine("0. Quitter");
            Console.WriteLine("========================================");
            Console.Write("Votre choix : ");
        }
        // Demande un choix numérique et recommence si la saisie est incorrecte
        public int LireChoix()
        {
            while (true)
            {
                string? saisie = Console.ReadLine();

                if (int.TryParse(saisie, out int choix))
                {
                    return choix;
                }

                Console.WriteLine("Veuillez entrer un nombre.");
                Console.Write("Votre choix : ");
            }
        }
        // Affiche le sous-menu d'une catégorie de gestion
        public void AfficherSousMenuGestion(string titre)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"       GESTION DES {titre}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("1. Ajouter");
            Console.WriteLine("2. Afficher");
            Console.WriteLine("3. Rechercher");
            Console.WriteLine("4. Modifier");
            Console.WriteLine("5. Supprimer");
            Console.WriteLine("0. Retour");
            Console.WriteLine("----------------------------------------");
            Console.Write("Votre choix : ");
        }
        // Affiche le sous-menu des moyennes et statistiques
        public void AfficherSousMenuMoyennes()
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("       MOYENNES ET STATISTIQUES");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("1. Moyenne générale de l'établissement");
            Console.WriteLine("2. Moyenne générale par classe");
            Console.WriteLine("3. Moyenne générale d'un élève");
            Console.WriteLine("4. Moyenne par matière");
            Console.WriteLine("5. Âge moyen des élèves par classe");
            Console.WriteLine("0. Retour");
            Console.WriteLine("----------------------------------------");
            Console.Write("Votre choix : ");
        }
    }
}