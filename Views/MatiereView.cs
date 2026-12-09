using System;
using System.Collections.Generic;
using SGPS.Models;

namespace SGPS.Views
{
    public class MatiereView
    {
        // Demande les informations d'une matière une par une
        public Matiere LireMatiere()
        {
            Matiere matiere = new Matiere();

            Console.Write("Entrez le nom de la matière : ");
            matiere.Nom = Console.ReadLine() ?? string.Empty;

            int coefficient;

            while (true)
            {
                Console.Write("Entrez le coefficient : ");

                if (int.TryParse(Console.ReadLine(), out coefficient))
                {
                    break;
                }

                Console.WriteLine("Veuillez entrer un nombre valide.");
            }

            matiere.Coefficient = coefficient;

            int enseignantId;

            while (true)
            {
                Console.Write("Entrez l'identifiant de l'enseignant : ");

                if (int.TryParse(Console.ReadLine(), out enseignantId))
                {
                    break;
                }

                Console.WriteLine("Veuillez entrer un identifiant valide.");
            }

            matiere.EnseignantId = enseignantId;

            return matiere;
        }

        // Affiche les informations d'une matière
        public void AfficherMatiere(Matiere matiere)
        {
            Console.WriteLine("ID | NOM | COEFFICIENT | ID ENSEIGNANT");
            Console.WriteLine("-------------------------------------");

            Console.WriteLine($"{matiere.Id} | {matiere.Nom} | {matiere.Coefficient} | {matiere.EnseignantId}");
        }

        // Affiche une liste de matières en colonnes
        public void AfficherListeMatieres(List<Matiere> matieres)
        {
            Console.WriteLine("ID  NOM                 COEFFICIENT  ID ENSEIGNANT");
            Console.WriteLine("--------------------------------------------------");

            foreach (Matiere matiere in matieres)
            {
                Console.WriteLine($"{matiere.Id,-4}{matiere.Nom,-20}{matiere.Coefficient,-13}{matiere.EnseignantId}");
            }
        }
    }
}