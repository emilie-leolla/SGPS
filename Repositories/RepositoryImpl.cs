using SGPS.Exceptions;
using SGPS.Models;

namespace SGPS.Repositories;

/// <summary>
/// Stockage en mémoire dans une liste : pas de base de données.
/// La même classe sert pour les élèves, les enseignants, les matières et les notes.
/// </summary>
public class RepositoryImpl<T> : IRepository<T> where T : IEntite
{
    private readonly List<T> _donnees = new();
    private int _prochainId = 1;

    public void Ajouter(T entite)
    {
        entite.Id = _prochainId;
        _prochainId++;
        _donnees.Add(entite);
    }

    public void Modifier(T entite)
    {
        int index = _donnees.FindIndex(x => x.Id == entite.Id);
        if (index == -1)
        {
            throw new ElementIntrouvableException($"Aucun élément avec le numéro {entite.Id}.");
        }
        _donnees[index] = entite;
    }

    public void Supprimer(int id)
    {
        T? element = ObtenirParId(id);
        if (element == null)
        {
            throw new ElementIntrouvableException($"Aucun élément avec le numéro {id}.");
        }
        _donnees.Remove(element);
    }

    public T? ObtenirParId(int id)
    {
        return _donnees.FirstOrDefault(x => x.Id == id);
    }

    public List<T> ObtenirTous()
    {
        return _donnees.ToList();
    }

    public List<T> Rechercher(Func<T, bool> critere)
    {
        return _donnees.Where(critere).ToList();
    }
}