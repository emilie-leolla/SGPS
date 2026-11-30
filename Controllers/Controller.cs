using SGPS.Exceptions;
using SGPS.Models;
using SGPS.Services;
using SGPS.Views;

namespace SGPS.Controllers;

/// <summary>
/// Reçoit le choix de l'utilisateur, appelle le bon service et transmet le résultat à la bonne vue.
/// Le Controller ne fait aucun calcul lui-même.
/// </summary>
public class Controller
{
    private readonly IService _service;
    private readonly MenuView _menu = new();
    private readonly EleveView _eleveView = new();
    private readonly EnseignantView _enseignantView = new();
    private readonly MatiereView _matiereView = new();
    private readonly NoteView _noteView = new();
    private readonly StatistiqueView _statistiqueView = new();

    public Controller(IService service)
    {
        _service = service;
    }

    public void Demarrer()
    {
        int choix;
        do
        {
            choix = _menu.AfficherMenuPrincipal();
            try
            {
                switch (choix)
                {
                    case 1:
                        MenuEleves();
                        break;
                    case 2:
                        MenuEnseignants();
                        break;
                    case 3:
                        MenuMatieres();
                        break;
                    case 4:
                        MenuNotes();
                        break;
                    case 5:
                        _statistiqueView.AfficherTaux(_service.CalculerTauxReussite());
                        MenuView.Pause();
                        break;
                    case 6:
                        MenuMoyennes();
                        break;
                    case 7:
                        _statistiqueView.AfficherEnseignantsAPrimer(
                            _service.ObtenirEnseignantsAPrimer(),
                            _service.GererMatieres(Operation.Lister));
                        MenuView.Pause();
                        break;
                    case 8:
                        _statistiqueView.AfficherBoursiers(_service.ObtenirElevesBoursiers());
                        MenuView.Pause();
                        break;
                    case 0:
                        Console.WriteLine("Fermeture de l'application. Au revoir !");
                        break;
                    default:
                        MenuView.AfficherErreur("Choix invalide.");
                        MenuView.Pause();
                        break;
                }
            }
            catch (SgpsException ex)
            {
                MenuView.AfficherErreur(ex.Message);
                MenuView.Pause();
            }
            catch (Exception ex)
            {
                MenuView.AfficherErreur("Erreur inattendue : " + ex.Message);
                MenuView.Pause();
            }
        } while (choix != 0);
    }

    // =====================================================================
    // 1. Élèves
    // =====================================================================
    private void MenuEleves()
    {
        int choix;
        do
        {
            choix = _menu.AfficherSousMenuGestion("GESTION DES ÉLÈVES");
            if (choix == 0) break;
            try
            {
                switch (choix)
                {
                    case 1:
                        _service.GererEleves(Operation.Ajouter, _eleveView.Saisir());
                        MenuView.AfficherSucces("Élève ajouté.");
                        break;
                    case 2:
                        _eleveView.AfficherListe(_service.GererEleves(Operation.Lister));
                        break;
                    case 3:
                        string texte = MenuView.LireTexte("Nom, prénom, matricule ou classe : ");
                        _eleveView.AfficherListe(_service.GererEleves(Operation.Rechercher, critere: texte));
                        break;
                    case 4:
                    {
                        _eleveView.AfficherListe(_service.GererEleves(Operation.Lister));
                        int id = MenuView.LireEntier("Numéro de l'élève à modifier : ");
                        Eleve actuel = _service.GererEleves(Operation.Lister).FirstOrDefault(e => e.Id == id)
                            ?? throw new ElementIntrouvableException($"Aucun élève avec le numéro {id}.");
                        _service.GererEleves(Operation.Modifier, _eleveView.SaisirModification(actuel));
                        MenuView.AfficherSucces("Élève modifié.");
                        break;
                    }
                    case 5:
                    {
                        int id = MenuView.LireEntier("Numéro de l'élève à supprimer : ");
                        _service.GererEleves(Operation.Supprimer, new Eleve { Id = id });
                        MenuView.AfficherSucces("Élève et ses notes supprimés.");
                        break;
                    }
                    default:
                        MenuView.AfficherErreur("Choix invalide.");
                        break;
                }
            }
            catch (SgpsException ex)
            {
                MenuView.AfficherErreur(ex.Message);
            }
            MenuView.Pause();
        } while (choix != 0);
    }

    // =====================================================================
    // 2. Enseignants
    // =====================================================================
    private void MenuEnseignants()
    {
        int choix;
        do
        {
            choix = _menu.AfficherSousMenuGestion("GESTION DES ENSEIGNANTS");
            if (choix == 0) break;
            try
            {
                switch (choix)
                {
                    case 1:
                        _service.GererEnseignants(Operation.Ajouter, _enseignantView.Saisir());
                        MenuView.AfficherSucces("Enseignant ajouté.");
                        break;
                    case 2:
                        _enseignantView.AfficherListe(_service.GererEnseignants(Operation.Lister));
                        break;
                    case 3:
                        string texte = MenuView.LireTexte("Nom, prénom ou spécialité : ");
                        _enseignantView.AfficherListe(_service.GererEnseignants(Operation.Rechercher, critere: texte));
                        break;
                    case 4:
                    {
                        _enseignantView.AfficherListe(_service.GererEnseignants(Operation.Lister));
                        int id = MenuView.LireEntier("Numéro de l'enseignant à modifier : ");
                        Enseignant actuel = _service.GererEnseignants(Operation.Lister).FirstOrDefault(e => e.Id == id)
                            ?? throw new ElementIntrouvableException($"Aucun enseignant avec le numéro {id}.");
                        _service.GererEnseignants(Operation.Modifier, _enseignantView.SaisirModification(actuel));
                        MenuView.AfficherSucces("Enseignant modifié.");
                        break;
                    }
                    case 5:
                    {
                        int id = MenuView.LireEntier("Numéro de l'enseignant à supprimer : ");
                        _service.GererEnseignants(Operation.Supprimer, new Enseignant { Id = id });
                        MenuView.AfficherSucces("Enseignant supprimé.");
                        break;
                    }
                    default:
                        MenuView.AfficherErreur("Choix invalide.");
                        break;
                }
            }
            catch (SgpsException ex)
            {
                MenuView.AfficherErreur(ex.Message);
            }
            MenuView.Pause();
        } while (choix != 0);
    }

    // =====================================================================
    // 3. Matières
    // =====================================================================
    private void MenuMatieres()
    {
        int choix;
        do
        {
            choix = _menu.AfficherSousMenuGestion("GESTION DES MATIÈRES");
            if (choix == 0) break;
            try
            {
                List<Enseignant> enseignants = _service.GererEnseignants(Operation.Lister);
                switch (choix)
                {
                    case 1:
                        _enseignantView.AfficherListe(enseignants);
                        _service.GererMatieres(Operation.Ajouter, _matiereView.Saisir());
                        MenuView.AfficherSucces("Matière ajoutée.");
                        break;
                    case 2:
                        _matiereView.AfficherListe(_service.GererMatieres(Operation.Lister), enseignants);
                        break;
                    case 3:
                        string texte = MenuView.LireTexte("Nom de la matière : ");
                        _matiereView.AfficherListe(_service.GererMatieres(Operation.Rechercher, critere: texte), enseignants);
                        break;
                    case 4:
                    {
                        _matiereView.AfficherListe(_service.GererMatieres(Operation.Lister), enseignants);
                        int id = MenuView.LireEntier("Numéro de la matière à modifier : ");
                        Matiere actuelle = _service.GererMatieres(Operation.Lister).FirstOrDefault(m => m.Id == id)
                            ?? throw new ElementIntrouvableException($"Aucune matière avec le numéro {id}.");
                        _service.GererMatieres(Operation.Modifier, _matiereView.SaisirModification(actuelle));
                        MenuView.AfficherSucces("Matière modifiée.");
                        break;
                    }
                    case 5:
                    {
                        int id = MenuView.LireEntier("Numéro de la matière à supprimer : ");
                        _service.GererMatieres(Operation.Supprimer, new Matiere { Id = id });
                        MenuView.AfficherSucces("Matière et ses notes supprimées.");
                        break;
                    }
                    default:
                        MenuView.AfficherErreur("Choix invalide.");
                        break;
                }
            }
            catch (SgpsException ex)
            {
                MenuView.AfficherErreur(ex.Message);
            }
            MenuView.Pause();
        } while (choix != 0);
    }

    // =====================================================================
    // 4. Notes
    // =====================================================================
    private void MenuNotes()
    {
        int choix;
        do
        {
            choix = _menu.AfficherSousMenuGestion("GESTION DES NOTES");
            if (choix == 0) break;
            try
            {
                List<Eleve> eleves = _service.GererEleves(Operation.Lister);
                List<Matiere> matieres = _service.GererMatieres(Operation.Lister);
                switch (choix)
                {
                    case 1:
                        _eleveView.AfficherListe(eleves);
                        _matiereView.AfficherListe(matieres, _service.GererEnseignants(Operation.Lister));
                        _service.GererNotes(Operation.Ajouter, _noteView.Saisir());
                        MenuView.AfficherSucces("Note ajoutée.");
                        break;
                    case 2:
                        _noteView.AfficherListe(_service.GererNotes(Operation.Lister), eleves, matieres);
                        break;
                    case 3:
                        string texte = MenuView.LireTexte("Nom ou matricule de l'élève, ou nom de la matière : ");
                        _noteView.AfficherListe(_service.GererNotes(Operation.Rechercher, critere: texte), eleves, matieres);
                        break;
                    case 4:
                    {
                        int id = MenuView.LireEntier("Numéro de la note à modifier : ");
                        Note actuelle = _service.GererNotes(Operation.Lister).FirstOrDefault(n => n.Id == id)
                            ?? throw new ElementIntrouvableException($"Aucune note avec le numéro {id}.");
                        _service.GererNotes(Operation.Modifier, _noteView.SaisirModification(actuelle));
                        MenuView.AfficherSucces("Note modifiée.");
                        break;
                    }
                    case 5:
                    {
                        int id = MenuView.LireEntier("Numéro de la note à supprimer : ");
                        _service.GererNotes(Operation.Supprimer, new Note { Id = id });
                        MenuView.AfficherSucces("Note supprimée.");
                        break;
                    }
                    default:
                        MenuView.AfficherErreur("Choix invalide.");
                        break;
                }
            }
            catch (SgpsException ex)
            {
                MenuView.AfficherErreur(ex.Message);
            }
            MenuView.Pause();
        } while (choix != 0);
    }

    // =====================================================================
    // 6. Moyennes
    // =====================================================================
    private void MenuMoyennes()
    {
        int choix;
        do
        {
            choix = _menu.AfficherSousMenuMoyennes();
            if (choix == 0) break;
            try
            {
                switch (choix)
                {
                    case 1:
                        _statistiqueView.AfficherMoyenne("Moyenne générale de l'établissement",
                            _service.CalculerMoyennes(TypeMoyenne.Etablissement));
                        break;
                    case 2:
                    {
                        string classe = MenuView.LireTexte("Classe (ex. Tle C) : ");
                        _statistiqueView.AfficherMoyenne($"Moyenne générale de la classe {classe}",
                            _service.CalculerMoyennes(TypeMoyenne.Classe, classe));
                        break;
                    }
                    case 3:
                    {
                        string matricule = MenuView.LireTexte("Matricule de l'élève : ");
                        _statistiqueView.AfficherMoyenne($"Moyenne générale de l'élève {matricule.ToUpper()}",
                            _service.CalculerMoyennes(TypeMoyenne.Eleve, matricule));
                        break;
                    }
                    case 4:
                    {
                        string matiere = MenuView.LireTexte("Nom de la matière : ");
                        _statistiqueView.AfficherMoyenne($"Moyenne en {matiere}",
                            _service.CalculerMoyennes(TypeMoyenne.Matiere, matiere));
                        break;
                    }
                    case 5:
                    {
                        string classe = MenuView.LireTexte("Classe (ex. Tle C) : ");
                        _statistiqueView.AfficherMoyenne($"Âge moyen de la classe {classe}",
                            _service.CalculerMoyennes(TypeMoyenne.AgeParClasse, classe), "ans");
                        break;
                    }
                    default:
                        MenuView.AfficherErreur("Choix invalide.");
                        break;
                }
            }
            catch (SgpsException ex)
            {
                MenuView.AfficherErreur(ex.Message);
            }
            MenuView.Pause();
        } while (choix != 0);
    }
}