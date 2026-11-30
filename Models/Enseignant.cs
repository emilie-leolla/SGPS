namespace SGPS.Models;

public class Enseignant : Personne
{
    public string Specialite { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;

    public Enseignant()
    {
    }

    public Enseignant(string nom, string prenom, int age, string specialite, string telephone)
        : base(nom, prenom, age)
    {
        Specialite = specialite;
        Telephone = telephone;
    }

    public override void Afficher()
    {
        Console.WriteLine($"{Id} - {Nom} {Prenom}, {Age} ans, {Specialite}, tél. {Telephone}");
    }
}