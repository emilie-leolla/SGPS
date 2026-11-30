using SGPS.Models;
using SGPS.Repositories;

namespace SGPS.Services;

/// <summary>
/// Partie commune du Service. Le code est découpé en trois fichiers (partial class) :
/// ServiceImpl.cs, ServiceImpl.Gestion.cs et ServiceImpl.Calculs.cs.
/// </summary>
public partial class ServiceImpl : IService
{
    public const double SeuilReussite = 10;
    public const double SeuilBourse = 15;
    public const double SeuilPrime = 15;

    private readonly IRepository<Eleve> _eleves;
    private readonly IRepository<Enseignant> _enseignants;
    private readonly IRepository<Matiere> _matieres;
    private readonly IRepository<Note> _notes;

    public ServiceImpl(IRepository<Eleve> eleves, IRepository<Enseignant> enseignants,
                       IRepository<Matiere> matieres, IRepository<Note> notes)
    {
        _eleves = eleves;
        _enseignants = enseignants;
        _matieres = matieres;
        _notes = notes;
    }

    /// <summary>Recherche sans tenir compte des majuscules, avec une partie du mot.</summary>
    private static bool Contient(string source, string texte)
    {
        return source.Contains(texte, StringComparison.OrdinalIgnoreCase);
    }

    private static bool Egal(string a, string b)
    {
        return string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}