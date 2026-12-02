namespace SGPS.Models
{
    public abstract class Personne
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public int Age { get; set; }

        public abstract void Afficher();
    }
}