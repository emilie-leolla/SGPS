namespace SGPS.Models
{
    public class Eleve : Personne
    {
        public string Matricule { get; set; } = string.Empty;
        public string Classe { get; set; } = string.Empty;

        public override void Afficher()
        {
            Console.WriteLine($"{Id} - {Nom} {Prenom}, {Age} ans, {Classe}, matricule {Matricule}");
        }
    }
}