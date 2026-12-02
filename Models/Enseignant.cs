namespace SGPS.Models
{
    public class Enseignant : Personne
    {
        public string Specialite { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;

        public override void Afficher()
        {
            Console.WriteLine($"{Id} - {Nom} {Prenom}, {Age} ans, {Specialite}, tél. {Telephone}");
        }
    }
}