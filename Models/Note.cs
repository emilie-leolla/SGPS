namespace SGPS.Models
{
    public class Note
    {
        public int Id { get; set; }
        public double Valeur { get; set; }
        public int EleveId { get; set; }
        public int MatiereId { get; set; }
    }
}