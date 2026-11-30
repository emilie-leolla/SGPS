namespace SGPS.Models;

public class Note : IEntite
{
    public int Id { get; set; }
    public double Valeur { get; set; }

    /// <summary>Numéro de l'élève qui a obtenu la note.</summary>
    public int EleveId { get; set; }

    /// <summary>Numéro de la matière concernée.</summary>
    public int MatiereId { get; set; }

    public Note()
    {
    }

    public Note(double valeur, int eleveId, int matiereId)
    {
        Valeur = valeur;
        EleveId = eleveId;
        MatiereId = matiereId;
    }

    public override string ToString() => $"{Id} - {Valeur}/20 (élève {EleveId}, matière {MatiereId})";
}