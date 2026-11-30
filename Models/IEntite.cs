namespace SGPS.Models;

/// <summary>
/// Tout objet rangé dans un repository possède un numéro unique.
/// </summary>
public interface IEntite
{
    int Id { get; set; }
}