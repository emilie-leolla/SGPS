using System;
using System.Collections.Generic;
using SGPS.Models;

namespace SGPS.Views
{
    public class EnseignantView
    {
        // Demande les informations d'un enseignant une par une
        public Enseignant LireEnseignant()
        {
            Enseignant enseignant = new Enseignant();

            Console.Write("Entrez le nom : ");
            enseignant.Nom = Console.ReadLine() ?? string.Empty;

            Console.Write("Entrez le prénom : ");
            enseignant.Prenom = Console.ReadLine() ?? string.Empty;

            int age;

            while (true)
            {
                Console.Write("Entrez l'âge : ");

                if (int.TryParse(Console.ReadLine(), out age))
                {
                    break;
                }

                Console.WriteLine("Veuillez entrer un nombre valide.");
            }

            enseignant.Age = age;

            Console.Write("Entrez la spécialité : ");
            enseignant.Specialite = Console.ReadLine() ?? string.Empty;

            Console.Write("Entrez le téléphone : ");
            enseignant.Telephone = Console.ReadLine() ?? string.Empty;

            return enseignant;
        }

        // Affiche les informations d'un enseignant
        public void AfficherEnseignant(Enseignant enseignant)
        {
            Console.WriteLine("ID | NOM | PRÉNOM | ÂGE | SPÉCIALITÉ | TÉLÉPHONE");
            Console.WriteLine("------------------------------------------------");

            Console.WriteLine($"{enseignant.Id} | {enseignant.Nom} | {enseignant.Prenom} | {enseignant.Age} | {enseignant.Specialite} | {enseignant.Telephone}");
        }

        // Affiche une liste d'enseignants en colonnes
        public void AfficherListeEnseignants(List<Enseignant> enseignants)
        {
            Console.WriteLine("ID  NOM          PRÉNOM       ÂGE  SPÉCIALITÉ       TÉLÉPHONE");
            Console.WriteLine("-------------------------------------------------------------");

            foreach (Enseignant enseignant in enseignants)
            {
                Console.WriteLine($"{enseignant.Id,-4}{enseignant.Nom,-13}{enseignant.Prenom,-13}{enseignant.Age,-5}{enseignant.Specialite,-17}{enseignant.Telephone}");
            }
        }
    }
}