using SGPS.Exceptions;
using SGPS.Models;
using SGPS.Repositories;

namespace SGPS.Services
{
    // Base du Service : les données, les seuils et les petites méthodes utiles à tous.
    // La gestion est dans ServiceImpl.Gestion.cs, les calculs dans ServiceImpl.Calculs.cs.
    public partial class ServiceImpl : IService
    {
        private const double SeuilReussite = 10;
        private const double SeuilBourse = 15;
        private const double SeuilPrime = 15;

        private readonly IRepository<Eleve> _eleves;
        private readonly IRepository<Enseignant> _enseignants;
        private readonly IRepository<Matiere> _matieres;
        private readonly IRepository<Note> _notes;

        public ServiceImpl(IRepository<Eleve> eleves,
                           IRepository<Enseignant> enseignants,
                           IRepository<Matiere> matieres,
                           IRepository<Note> notes)
        {
            _eleves = eleves;
            _enseignants = enseignants;
            _matieres = matieres;
            _notes = notes;
        }

        // Vrai si "source" contient "texte", sans tenir compte des majuscules
        private static bool Contient(string source, string texte)
        {
            return source.Contains(texte.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        // Vrai si les deux textes sont égaux, sans tenir compte des majuscules ni des espaces autour
        private static bool Egal(string a, string b)
        {
            return string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        // Refuse une recherche avec un texte vide
        private static void VerifierCritere(string? critere)
        {
            if (string.IsNullOrWhiteSpace(critere))
                throw new DonneeInvalideException("Le texte de recherche est vide.");
        }

        // Refuse un objet manquant (null)
        private static T Obligatoire<T>(T? objet, string nom) where T : class
        {
            return objet ?? throw new DonneeInvalideException($"Aucun(e) {nom} fourni(e).");
        }
    }
}