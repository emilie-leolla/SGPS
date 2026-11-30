namespace SGPS.Models;

public class Matiere : IEntite
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public int Coefficient { get; set; }

    /// <summary>Numéro de l'enseignant qui donne cette matière.</summary>
    public int EnseignantId { get; set; }

    public Matiere()
    {
    }

    public Matiere(string nom, int coefficient, int enseignantId)
    {
        Nom = nom;
        Coefficient = coefficient;
        EnseignantId = enseignantId;
    }

    public override string ToString() => $"{Id} - {Nom} (coef. {Coefficient})";
}