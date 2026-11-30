using SGPS.Models;

namespace SGPS.Views;

/// <summary>Saisie et affichage des notes.</summary>
public class NoteView
{
    public Note Saisir()
    {
        MenuView.AfficherTitre("NOUVELLE NOTE");
        int eleveId = MenuView.LireEntier("Numéro de l'élève : ");
        int matiereId = MenuView.LireEntier("Numéro de la matière : ");
        double valeur = MenuView.LireDecimal("Note sur 20 : ");
        return new Note(valeur, eleveId, matiereId);
    }

    public Note SaisirModification(Note actuelle)
    {
        MenuView.AfficherTitre("MODIFIER UNE NOTE (Entrée = garder)");
        return new Note
        {
            Id = actuelle.Id,
            EleveId = MenuView.LireEntierOuGarder("Numéro de l'élève", actuelle.EleveId),
            MatiereId = MenuView.LireEntierOuGarder("Numéro de la matière", actuelle.MatiereId),
            Valeur = MenuView.LireDecimalOuGarder("Note sur 20", actuelle.Valeur)
        };
    }

    public void AfficherListe(List<Note> notes, List<Eleve> eleves, List<Matiere> matieres)
    {
        MenuView.AfficherTitre("LISTE DES NOTES");
        if (notes.Count == 0)
        {
            Console.WriteLine("Aucune note.");
            return;
        }
        Console.WriteLine($"{"N°",-5}{"Élève",-28}{"Matière",-20}{"Note",-6}");
        Console.WriteLine(new string('-', 59));
        foreach (Note n in notes)
        {
            Eleve? eleve = eleves.FirstOrDefault(e => e.Id == n.EleveId);
            Matiere? matiere = matieres.FirstOrDefault(m => m.Id == n.MatiereId);
            string nomEleve = eleve == null ? "(inconnu)" : $"{eleve.Id} - {eleve.NomComplet}";
            string nomMatiere = matiere?.Nom ?? "(inconnue)";
            Console.WriteLine($"{n.Id,-5}{MenuView.Couper(nomEleve, 27),-28}{MenuView.Couper(nomMatiere, 19),-20}{n.Valeur.ToString("0.##", MenuView.Fr),-6}");
        }
        Console.WriteLine($"{notes.Count} note(s).");
    }
}