using SGPS.Models;
using SGPS.Repositories;
using SGPS.Services;
using SGPS.Controllers;

// Création des 4 repositories
var eleves = new RepositoryImpl<Eleve>(
    e => e.Id,
    (e, id) => e.Id = id
);

var enseignants = new RepositoryImpl<Enseignant>(
    e => e.Id,
    (e, id) => e.Id = id
);

var matieres = new RepositoryImpl<Matiere>(
    m => m.Id,
    (m, id) => m.Id = id
);

var notes = new RepositoryImpl<Note>(
    n => n.Id,
    (n, id) => n.Id = id
);
// Création du service avec les 4 repositories
IService service = new ServiceImpl(
    eleves,
    enseignants,
    matieres,
    notes
);
// Création du contrôleur
Controller controller = new Controller(service);

// Lancement de l'application
controller.Executer();