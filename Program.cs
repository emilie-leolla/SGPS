using System.Text;
using SGPS.Controllers;
using SGPS.Data;
using SGPS.Models;
using SGPS.Repositories;
using SGPS.Services;

// Pour afficher correctement les accents dans la console
Console.OutputEncoding = Encoding.UTF8;

// 1. Les repositories : les données sont gardées dans des listes
IRepository<Eleve> eleves = new RepositoryImpl<Eleve>();
IRepository<Enseignant> enseignants = new RepositoryImpl<Enseignant>();
IRepository<Matiere> matieres = new RepositoryImpl<Matiere>();
IRepository<Note> notes = new RepositoryImpl<Note>();

// 2. Le service, qui contient les règles de gestion et les calculs
IService service = new ServiceImpl(eleves, enseignants, matieres, notes);

// 3. Les données de démonstration
DonneesTest.Charger(service);

// 4. Le controller, qui affiche le menu et appelle le service
var controller = new Controller(service);
controller.Demarrer();