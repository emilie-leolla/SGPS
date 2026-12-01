namespace SGPS.Models{
    public abstract class personne{
        public int id {get; set; }
        public string nom { get; set; }
        public string prenom { get; set; }
        public int age {get; set; }
   
    public abstract void afficher();
     }
}