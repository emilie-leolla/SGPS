using SGPS.Models;

namespace SGPS.Repositories;

/// <summary>
/// Contrat de stockage des données (Repository en interface).
/// </summary>
public interface IRepository<T> where T : IEntite
{
    void Ajouter(T entite);
    void Modifier(T entite);
    void Supprimer(int id);
    T? ObtenirParId(int id);
    List<T> ObtenirTous();
    List<T> Rechercher(Func<T, bool> critere);
}