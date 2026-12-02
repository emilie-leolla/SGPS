namespace SGPS.Repositories
{
    public interface IRepository<T>
    {
        void Ajouter(T element);
        void Modifier(T element);
        void Supprimer(int id);
        T? ObtenirParId(int id);
        List<T> ObtenirTous();
        List<T> Rechercher(Func<T, bool> condition);
    }
}