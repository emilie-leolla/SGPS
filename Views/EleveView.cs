using System;
using System.Collections.Generic;
using SGPS.Models;

namespace SGPS.Views
{
    public class EleveView
    {
        // Demande les informations d'un élève une par une
        public Eleve LireEleve()
        {
            Eleve eleve = new Eleve();

            Console.Write("Entrez le nom : ");
            eleve.Nom = Console.ReadLine() ?? string.Empty;

            Console.Write("Entrez le prénom : ");
            eleve.Prenom = Console.ReadLine() ?? string.Empty;

            Console.Write("Entrez l'âge : ");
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

            eleve.Age = age;

            Console.Write("Entrez le matricule : ");
            eleve.Matricule = Console.ReadLine() ?? string.Empty;

            Console.Write("Entrez la classe : ");
            eleve.Classe = Console.ReadLine() ?? string.Empty;

            return eleve;
        }

        // Affiche les informations d'un élève
        public void AfficherEleve(Eleve eleve)
        {
            Console.WriteLine("ID | NOM | PRÉNOM | ÂGE | MATRICULE | CLASSE");
            Console.WriteLine("--------------------------------------------");

            Console.WriteLine($"{eleve.Id} | {eleve.Nom} | {eleve.Prenom} | {eleve.Age} | {eleve.Matricule} | {eleve.Classe}");
        }

        // Affiche une liste d'élèves en colonnes
        public void AfficherListeEleves(List<Eleve> eleves)
        {
            Console.WriteLine("ID  NOM          PRÉNOM       ÂGE  MATRICULE     CLASSE");
            Console.WriteLine("-------------------------------------------------------");

            foreach (Eleve eleve in eleves)
            {
                Console.WriteLine($"{eleve.Id,-4}{eleve.Nom,-13}{eleve.Prenom,-13}{eleve.Age,-5}{eleve.Matricule,-14}{eleve.Classe}");
            }
        }
    }
}