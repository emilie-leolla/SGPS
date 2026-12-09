namespace SGPS.Models
{
    public class Matiere
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public int Coefficient { get; set; }
        public int EnseignantId { get; set; }
    }
}