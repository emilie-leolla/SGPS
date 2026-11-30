namespace SGPS.Exceptions;

/// <summary>
/// Levée quand une donnée saisie ne respecte pas les règles de gestion
/// (champ vide, note hors de 0-20, matricule déjà utilisé, etc.).
/// </summary>
public class DonneeInvalideException : SgpsException
{
    public DonneeInvalideException(string message) : base(message)
    {
    }
}