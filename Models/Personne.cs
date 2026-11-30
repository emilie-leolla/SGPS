namespace SGPS.Models;

/// <summary>
/// Classe abstraite : informations communes à un élève et à un enseignant.
/// On ne crée jamais une Personne directement.
/// </summary>
public abstract class Personne : IEntite
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public int Age { get; set; }

    protected Personne()
    {
    }

    protected Personne(string nom, string prenom, int age)
    {
        Nom = nom;
        Prenom = prenom;
        Age = age;
    }

    public string NomComplet => $"{Nom} {Prenom}";

    /// <summary>Chaque classe enfant affiche ses informations à sa façon.</summary>
    public abstract void Afficher();
}