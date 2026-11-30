namespace SGPS.Models;

/// <summary>Les opérations possibles dans les menus de gestion (1 à 4).</summary>
public enum Operation
{
    Ajouter,
    Modifier,
    Supprimer,
    Rechercher,
    Lister
}

/// <summary>Les calculs proposés dans le menu 6.</summary>
public enum TypeMoyenne
{
    Etablissement,
    Classe,
    Eleve,
    Matiere,
    AgeParClasse
}