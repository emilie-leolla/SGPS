namespace SGPS.Models;

public class Eleve : Personne
{
    public string Matricule { get; set; } = string.Empty;
    public string Classe { get; set; } = string.Empty;

    public Eleve()
    {
    }

    public Eleve(string nom, string prenom, int age, string matricule, string classe)
        : base(nom, prenom, age)
    {
        Matricule = matricule;
        Classe = classe;
    }

    public override void Afficher()
    {
        Console.WriteLine($"{Id} - {Nom} {Prenom}, {Age} ans, {Classe}, matricule {Matricule}");
    }
}