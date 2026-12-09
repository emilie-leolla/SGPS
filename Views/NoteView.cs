using System;
using System.Collections.Generic;
using SGPS.Models;

namespace SGPS.Views
{
    public class NoteView
    {
        // Demande les informations d'une note une par une
        public Note LireNote()
        {
            Note note = new Note();

            double valeur;

            while (true)
            {
                Console.Write("Entrez la valeur de la note : ");

                if (double.TryParse(Console.ReadLine(), out valeur))
                {
                    break;
                }

                Console.WriteLine("Veuillez entrer une valeur numérique valide.");
            }

            note.Valeur = valeur;

            int eleveId;

            while (true)
            {
                Console.Write("Entrez l'identifiant de l'élève : ");

                if (int.TryParse(Console.ReadLine(), out eleveId))
                {
                    break;
                }

                Console.WriteLine("Veuillez entrer un identifiant valide.");
            }

            note.EleveId = eleveId;

            int matiereId;

            while (true)
            {
                Console.Write("Entrez l'identifiant de la matière : ");

                if (int.TryParse(Console.ReadLine(), out matiereId))
                {
                    break;
                }

                Console.WriteLine("Veuillez entrer un identifiant valide.");
            }

            note.MatiereId = matiereId;

            return note;
        }

        // Affiche les informations d'une note
        public void AfficherNote(Note note)
        {
            Console.WriteLine("ID | VALEUR | ID ÉLÈVE | ID MATIÈRE");
            Console.WriteLine("----------------------------------");

            Console.WriteLine($"{note.Id} | {note.Valeur} | {note.EleveId} | {note.MatiereId}");
        }

        // Affiche une liste de notes en colonnes
        public void AfficherListeNotes(List<Note> notes)
        {
            Console.WriteLine("ID  VALEUR  ID ÉLÈVE  ID MATIÈRE");
            Console.WriteLine("--------------------------------");

            foreach (Note note in notes)
            {
                Console.WriteLine($"{note.Id,-4}{note.Valeur,-8}{note.EleveId,-10}{note.MatiereId}");
            }
        }
    }
}