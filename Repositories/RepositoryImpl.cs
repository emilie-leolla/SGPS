namespace SGPS.Repositories
{
    public class RepositoryImpl<T> : IRepository<T>
    {
        private readonly List<T> _elements = new List<T>();
        private readonly Func<T, int> _lireId;
        private readonly Action<T, int> _ecrireId;
        private int _prochainId = 1;

        public RepositoryImpl(Func<T, int> lireId, Action<T, int> ecrireId)
        {
            _lireId = lireId;
            _ecrireId = ecrireId;
        }

        public void Ajouter(T element)
        {
            _ecrireId(element, _prochainId);
            _prochainId++;
            _elements.Add(element);
        }

        public void Modifier(T element)
        {
            int index = _elements.FindIndex(e => _lireId(e) == _lireId(element));
            if (index >= 0)
            {
                _elements[index] = element;
            }
        }

        public void Supprimer(int id)
        {
            _elements.RemoveAll(e => _lireId(e) == id);
        }

        public T? ObtenirParId(int id)
        {
            return _elements.FirstOrDefault(e => _lireId(e) == id);
        }

        public List<T> ObtenirTous()
        {
            return new List<T>(_elements);
        }

        public List<T> Rechercher(Func<T, bool> condition)
        {
            return _elements.Where(condition).ToList();
        }
    }
}