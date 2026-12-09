using SGPS.Models;
using SGPS.Services;

namespace SGPS.Data
{
    // Données de démonstration chargées au lancement de l'application.
    // Tout passe par le Service, pour que les règles de gestion soient respectées.
    public static class DonneesTest
    {
        public static void Charger(IService service)
        {
            // ---------- 4 enseignants ----------
            int essomba = AjouterEnseignant(service, "ESSOMBA", "Paul", 45, "Mathématiques", "677 11 22 33");
            int njikam = AjouterEnseignant(service, "NJIKAM", "Aline", 38, "Physique", "699 44 55 66");
            int mbarga = AjouterEnseignant(service, "MBARGA", "Rose", 41, "Français", "655 77 88 99");
            int tchamba = AjouterEnseignant(service, "TCHAMBA", "Eric", 35, "Anglais", "670 12 34 56");

            // ---------- 5 matières avec leurs coefficients ----------
            int[] matieres =
            {
                AjouterMatiere(service, "Mathématiques", 4, essomba),
                AjouterMatiere(service, "Physique", 3, njikam),
                AjouterMatiere(service, "Français", 3, mbarga),
                AjouterMatiere(service, "Anglais", 2, tchamba),
                AjouterMatiere(service, "Informatique", 2, essomba)
            };

            // ---------- 10 élèves dans 3 classes, avec leurs notes ----------
            // Notes dans l'ordre : Maths, Physique, Français, Anglais, Informatique
            AjouterEleve(service, matieres, "NGO", "Marie", 17, "E001", "Tle C", 18, 17, 16, 18, 18);
            AjouterEleve(service, matieres, "FOUDA", "Jean", 18, "E002", "Tle C", 17, 16, 15, 17, 17);
            AjouterEleve(service, matieres, "ATANGANA", "Paul", 17, "E003", "Tle C", 15, 16, 14, 17, 17);
            AjouterEleve(service, matieres, "MVOGO", "Claire", 18, "E004", "Tle C", 8, 9, 10, 12, 9);
            AjouterEleve(service, matieres, "EYENGA", "Sandrine", 16, "E005", "1re D", 12, 13, 14, 15, 15);
            AjouterEleve(service, matieres, "OWONA", "Patrick", 17, "E006", "1re D", 14, 12, 13, 16, 14);
            AjouterEleve(service, matieres, "NANA", "Brice", 16, "E007", "1re D", 9, 10, 11, 14, 10);
            AjouterEleve(service, matieres, "KAMGA", "Linda", 15, "E008", "2nde A", 13, 14, 15, 17, 15);
            AjouterEleve(service, matieres, "ABENA", "Joël", 16, "E009", "2nde A", 11, 10, 12, 15, 11);
            AjouterEleve(service, matieres, "MBALLA", "Grace", 15, "E010", "2nde A", 16, 15, 17, 19, 16);
        }

        // Ajoute un enseignant et renvoie le numéro qu'il a reçu
        private static int AjouterEnseignant(IService service, string nom, string prenom, int age,
                                             string specialite, string telephone)
        {
            var enseignant = new Enseignant
            {
                Nom = nom,
                Prenom = prenom,
                Age = age,
                Specialite = specialite,
                Telephone = telephone
            };
            return service.GererEnseignants(Operation.Ajouter, enseignant)[0].Id;
        }

        // Ajoute une matière et renvoie le numéro qu'elle a reçu
        private static int AjouterMatiere(IService service, string nom, int coefficient, int enseignantId)
        {
            var matiere = new Matiere
            {
                Nom = nom,
                Coefficient = coefficient,
                EnseignantId = enseignantId
            };
            return service.GererMatieres(Operation.Ajouter, matiere)[0].Id;
        }

        // Ajoute un élève puis une note dans chaque matière
        private static void AjouterEleve(IService service, int[] matieres, string nom, string prenom, int age,
                                         string matricule, string classe, params double[] notes)
        {
            var eleve = new Eleve
            {
                Nom = nom,
                Prenom = prenom,
                Age = age,
                Matricule = matricule,
                Classe = classe
            };
            int eleveId = service.GererEleves(Operation.Ajouter, eleve)[0].Id;

            for (int i = 0; i < notes.Length; i++)
            {
                var note = new Note
                {
                    Valeur = notes[i],
                    EleveId = eleveId,
                    MatiereId = matieres[i]
                };
                service.GererNotes(Operation.Ajouter, note);
            }
        }
    }
}