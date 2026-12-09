using System;
using System.Collections.Generic;
using System.Globalization;
using SGPS.Models;

namespace SGPS.Views
{
    public class StatistiqueView
    {
        // Format utilisé pour afficher les nombres avec deux décimales
        private readonly CultureInfo culture = new CultureInfo("fr-FR");

        // Affiche le taux de réussite
        public void AfficherTauxReussite(double taux)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("             TAUX DE RÉUSSITE");
            Console.WriteLine("========================================");

            Console.WriteLine($"Taux de réussite : {taux.ToString("F2", culture)} %");

            Console.WriteLine("========================================");
        }

        // Affiche une moyenne avec son intitulé
        public void AfficherMoyenne(string titre, double moyenne)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine(titre);
            Console.WriteLine("----------------------------------------");

            Console.WriteLine($"Moyenne : {moyenne.ToString("F2", culture)}/20");

            Console.WriteLine("----------------------------------------");
        }

        // Affiche la liste des élèves boursiers dans l'ordre du classement
        public void AfficherElevesBoursiers(List<(Eleve Eleve, double Moyenne)> eleves)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("          ÉLÈVES ÉLIGIBLES À LA BOURSE");
            Console.WriteLine("========================================");

            if (eleves.Count == 0)
            {
                Console.WriteLine("Aucun élève n'est éligible à la bourse.");
                return;
            }

            int rang = 1;

            foreach (var element in eleves)
            {
                Console.WriteLine(
                    $"{rang}. {element.Eleve.Nom} {element.Eleve.Prenom} - " +
                    $"{element.Moyenne.ToString("F2", culture)}/20");

                rang++;
            }

            Console.WriteLine("========================================");
        }

        // Affiche la liste des enseignants éligibles à la prime
        public void AfficherEnseignantsAPrimer(List<(Enseignant Enseignant, double Moyenne)> enseignants)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("       ENSEIGNANTS ÉLIGIBLES À LA PRIME");
            Console.WriteLine("========================================");

            if (enseignants.Count == 0)
            {
                Console.WriteLine("Aucun enseignant n'est éligible à la prime.");
                return;
            }

            int rang = 1;

            foreach (var element in enseignants)
            {
                Console.WriteLine(
                    $"{rang}. {element.Enseignant.Nom} {element.Enseignant.Prenom} - " +
                    $"{element.Moyenne.ToString("F2", culture)}/20");

                rang++;
            }

            Console.WriteLine("========================================");
        }
    }
}