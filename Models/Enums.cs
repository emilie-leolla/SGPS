namespace SGPS.Models
{
    // Les actions possibles dans les menus de gestion
    public enum Operation
    {
        Ajouter,
        Modifier,
        Supprimer,
        Rechercher,
        Lister
    }

    // Les différentes moyennes que l'on peut calculer
    public enum TypeMoyenne
    {
        Etablissement,
        Classe,
        Eleve,
        Matiere,
        AgeParClasse
    }
}