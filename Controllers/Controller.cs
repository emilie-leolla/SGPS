using System;
using SGPS.Models;
using SGPS.Services;
using SGPS.Views;

namespace SGPS.Controllers
{
    public class Controller
    {
        // Le Service permet d'effectuer les opérations et les calculs
        private readonly IService _service;

        // Les différentes vues de l'application
        private readonly MenuView _menuView = new MenuView();
        private readonly EleveView _eleveView = new EleveView();
        private readonly EnseignantView _enseignantView = new EnseignantView();
        private readonly MatiereView _matiereView = new MatiereView();
        private readonly NoteView _noteView = new NoteView();
        private readonly StatistiqueView _statistiqueView = new StatistiqueView();

        // Constructeur du contrôleur
        public Controller(IService service)
        {
            _service = service;
        }

        // Lance le menu principal de l'application
        public void Executer()
        {
            int choix;

            do
            {
                _menuView.AfficherMenuPrincipal();
                choix = _menuView.LireChoix();

                try
                {
                    switch (choix)
                    {
                        case 1:
                            GererEleves();
                            break;

                        case 2:
                            GererEnseignants();
                            break;

                        case 3:
                            GererMatieres();
                            break;

                        case 4:
                            GererNotes();
                            break;

                        case 5:
                            AfficherTauxReussite();
                            break;

                        case 6:
                            GererMoyennes();
                            break;

                        case 7:
                            AfficherEnseignantsAPrimer();
                            break;

                        case 8:
                            AfficherElevesBoursiers();
                            break;

                        case 0:
                            Console.WriteLine("Au revoir !");
                            break;

                        default:
                            Console.WriteLine("Choix invalide. Veuillez réessayer.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }

            } while (choix != 0);
        }

        // Gère les différentes opérations sur les élèves
        private void GererEleves()
        {
            int choix;

            do
            {
                _menuView.AfficherSousMenuGestion("ÉLÈVES");
                choix = _menuView.LireChoix();

                try
                {
                    switch (choix)
                    {
                        case 1:
                            // Ajouter un élève
                            Eleve nouvelEleve = _eleveView.LireEleve();
                            _service.GererEleves(Operation.Ajouter, nouvelEleve);
                            Console.WriteLine("Élève ajouté avec succès !");
                            break;

                        case 2:
                            // Afficher tous les élèves
                            var eleves = _service.GererEleves(Operation.Lister);
                            _eleveView.AfficherListeEleves(eleves);
                            break;

                        case 3:
                            // Rechercher un élève
                            Console.Write("Entrez le critère de recherche : ");
                            string critere = Console.ReadLine() ?? string.Empty;

                            var resultats = _service.GererEleves(
                                Operation.Rechercher,
                                critere: critere);

                            _eleveView.AfficherListeEleves(resultats);
                            break;

                        case 4:
                            // Modifier un élève
                            int idModification = LireIdentifiant();
                            Eleve eleveModifie = _eleveView.LireEleve();
                            eleveModifie.Id = idModification;

                            _service.GererEleves(Operation.Modifier, eleveModifie);
                            Console.WriteLine("Élève modifié avec succès !");
                            break;

                        case 5:
                            // Supprimer un élève
                            int idSuppression = LireIdentifiant();

                            Eleve eleveASupprimer = new Eleve
                            {
                                Id = idSuppression
                            };

                            _service.GererEleves(Operation.Supprimer, eleveASupprimer);
                            Console.WriteLine("Élève supprimé avec succès !");
                            break;

                        case 0:
                            Console.WriteLine("Retour au menu principal.");
                            break;

                        default:
                            Console.WriteLine("Choix invalide.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }

            } while (choix != 0);
        }

        // Gère les différentes opérations sur les enseignants
        private void GererEnseignants()
        {
            int choix;

            do
            {
                _menuView.AfficherSousMenuGestion("ENSEIGNANTS");
                choix = _menuView.LireChoix();

                try
                {
                    switch (choix)
                    {
                        case 1:
                            Enseignant nouvelEnseignant = _enseignantView.LireEnseignant();
                            _service.GererEnseignants(Operation.Ajouter, nouvelEnseignant);
                            Console.WriteLine("Enseignant ajouté avec succès !");
                            break;

                        case 2:
                            var enseignants = _service.GererEnseignants(Operation.Lister);
                            _enseignantView.AfficherListeEnseignants(enseignants);
                            break;

                        case 3:
                            Console.Write("Entrez le critère de recherche : ");
                            string critere = Console.ReadLine() ?? string.Empty;

                            var resultats = _service.GererEnseignants(
                                Operation.Rechercher,
                                critere: critere);

                            _enseignantView.AfficherListeEnseignants(resultats);
                            break;

                        case 4:
                            int idModification = LireIdentifiant();
                            Enseignant enseignantModifie = _enseignantView.LireEnseignant();
                            enseignantModifie.Id = idModification;

                            _service.GererEnseignants(Operation.Modifier, enseignantModifie);
                            Console.WriteLine("Enseignant modifié avec succès !");
                            break;

                        case 5:
                            int idSuppression = LireIdentifiant();

                            Enseignant enseignantASupprimer = new Enseignant
                            {
                                Id = idSuppression
                            };

                            _service.GererEnseignants(Operation.Supprimer, enseignantASupprimer);
                            Console.WriteLine("Enseignant supprimé avec succès !");
                            break;

                        case 0:
                            Console.WriteLine("Retour au menu principal.");
                            break;

                        default:
                            Console.WriteLine("Choix invalide.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }

            } while (choix != 0);
        }

        // Gère les différentes opérations sur les matières
        private void GererMatieres()
        {
            int choix;

            do
            {
                _menuView.AfficherSousMenuGestion("MATIÈRES");
                choix = _menuView.LireChoix();

                try
                {
                    switch (choix)
                    {
                        case 1:
                            Matiere nouvelleMatiere = _matiereView.LireMatiere();
                            _service.GererMatieres(Operation.Ajouter, nouvelleMatiere);
                            Console.WriteLine("Matière ajoutée avec succès !");
                            break;

                        case 2:
                            var matieres = _service.GererMatieres(Operation.Lister);
                            _matiereView.AfficherListeMatieres(matieres);
                            break;

                        case 3:
                            Console.Write("Entrez le critère de recherche : ");
                            string critere = Console.ReadLine() ?? string.Empty;

                            var resultats = _service.GererMatieres(
                                Operation.Rechercher,
                                critere: critere);

                            _matiereView.AfficherListeMatieres(resultats);
                            break;

                        case 4:
                            int idModification = LireIdentifiant();
                            Matiere matiereModifiee = _matiereView.LireMatiere();
                            matiereModifiee.Id = idModification;

                            _service.GererMatieres(Operation.Modifier, matiereModifiee);
                            Console.WriteLine("Matière modifiée avec succès !");
                            break;

                        case 5:
                            int idSuppression = LireIdentifiant();

                            Matiere matiereASupprimer = new Matiere
                            {
                                Id = idSuppression
                            };

                            _service.GererMatieres(Operation.Supprimer, matiereASupprimer);
                            Console.WriteLine("Matière supprimée avec succès !");
                            break;

                        case 0:
                            Console.WriteLine("Retour au menu principal.");
                            break;

                        default:
                            Console.WriteLine("Choix invalide.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }

            } while (choix != 0);
        }

        // Gère les différentes opérations sur les notes
        private void GererNotes()
        {
            int choix;

            do
            {
                _menuView.AfficherSousMenuGestion("NOTES");
                choix = _menuView.LireChoix();

                try
                {
                    switch (choix)
                    {
                        case 1:
                            Note nouvelleNote = _noteView.LireNote();
                            _service.GererNotes(Operation.Ajouter, nouvelleNote);
                            Console.WriteLine("Note ajoutée avec succès !");
                            break;

                        case 2:
                            var notes = _service.GererNotes(Operation.Lister);
                            _noteView.AfficherListeNotes(notes);
                            break;

                        case 3:
                            Console.Write("Entrez le critère de recherche : ");
                            string critere = Console.ReadLine() ?? string.Empty;

                            var resultats = _service.GererNotes(
                                Operation.Rechercher,
                                critere: critere);

                            _noteView.AfficherListeNotes(resultats);
                            break;

                        case 4:
                            int idModification = LireIdentifiant();
                            Note noteModifiee = _noteView.LireNote();
                            noteModifiee.Id = idModification;

                            _service.GererNotes(Operation.Modifier, noteModifiee);
                            Console.WriteLine("Note modifiée avec succès !");
                            break;

                        case 5:
                            int idSuppression = LireIdentifiant();

                            Note noteASupprimer = new Note
                            {
                                Id = idSuppression
                            };

                            _service.GererNotes(Operation.Supprimer, noteASupprimer);
                            Console.WriteLine("Note supprimée avec succès !");
                            break;

                        case 0:
                            Console.WriteLine("Retour au menu principal.");
                            break;

                        default:
                            Console.WriteLine("Choix invalide.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }

            } while (choix != 0);
        }

        // Calcule et affiche le taux de réussite
        private void AfficherTauxReussite()
        {
            try
            {
                double taux = _service.CalculerTauxReussite();

                _statistiqueView.AfficherTauxReussite(taux);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
            }
        }

        // Gère les différentes moyennes et statistiques
        private void GererMoyennes()
        {
            int choix;

            do
            {
                _menuView.AfficherSousMenuMoyennes();
                choix = _menuView.LireChoix();

                try
                {
                    switch (choix)
                    {
                        case 1:
                            // Moyenne générale de l'établissement
                            double moyenneEtablissement = _service.CalculerMoyennes(
                                TypeMoyenne.Etablissement);

                            _statistiqueView.AfficherMoyenne(
                                "Moyenne générale de l'établissement",
                                moyenneEtablissement);
                            break;

                        case 2:
                            // Moyenne générale par classe
                            Console.Write("Entrez le nom de la classe : ");
                            string classe = Console.ReadLine() ?? string.Empty;

                            double moyenneClasse = _service.CalculerMoyennes(
                                TypeMoyenne.Classe, classe);

                            _statistiqueView.AfficherMoyenne(
                                $"Moyenne de la classe {classe}",
                                moyenneClasse);
                            break;

                        case 3:
                            // Moyenne générale d'un élève
                            Console.Write("Entrez le critère d'identification de l'élève : ");
                            string eleve = Console.ReadLine() ?? string.Empty;

                            double moyenneEleve = _service.CalculerMoyennes(
                                TypeMoyenne.Eleve, eleve);

                            _statistiqueView.AfficherMoyenne(
                                $"Moyenne de l'élève {eleve}",
                                moyenneEleve);
                            break;

                        case 4:
                            // Moyenne par matière
                            Console.Write("Entrez le nom de la matière : ");
                            string matiere = Console.ReadLine() ?? string.Empty;

                            double moyenneMatiere = _service.CalculerMoyennes(
                                TypeMoyenne.Matiere, matiere);

                            _statistiqueView.AfficherMoyenne(
                                $"Moyenne en {matiere}",
                                moyenneMatiere);
                            break;

                        case 5:
                            // Âge moyen des élèves par classe
                            Console.Write("Entrez le nom de la classe : ");
                            string classeAge = Console.ReadLine() ?? string.Empty;

                            double ageMoyen = _service.CalculerMoyennes(
                                TypeMoyenne.AgeParClasse, classeAge);

                            _statistiqueView.AfficherMoyenne(
                                $"Âge moyen de la classe {classeAge}",
                                ageMoyen);
                            break;

                        case 0:
                            Console.WriteLine("Retour au menu principal.");
                            break;

                        default:
                            Console.WriteLine("Choix invalide.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }

            } while (choix != 0);
        }

        // Affiche la liste des enseignants éligibles à la prime
        private void AfficherEnseignantsAPrimer()
        {
            try
            {
                var enseignants = _service.ObtenirEnseignantsAPrimer();

                _statistiqueView.AfficherEnseignantsAPrimer(enseignants);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
            }
        }

        // Affiche la liste des élèves éligibles à la bourse
        private void AfficherElevesBoursiers()
        {
            try
            {
                var eleves = _service.ObtenirElevesBoursiers();

                _statistiqueView.AfficherElevesBoursiers(eleves);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
            }
        }

        // Demande un identifiant et vérifie que la saisie est numérique
        private int LireIdentifiant()
        {
            int id;

            while (true)
            {
                Console.Write("Entrez l'identifiant : ");

                if (int.TryParse(Console.ReadLine(), out id))
                {
                    return id;
                }

                Console.WriteLine("Veuillez entrer un identifiant valide.");
            }
        }
    }
}