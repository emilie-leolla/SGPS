namespace SGPS.Exceptions;

/// <summary>
/// Levée quand un élève, un enseignant, une matière ou une note n'existe pas.
/// </summary>
public class ElementIntrouvableException : SgpsException
{
    public ElementIntrouvableException(string message) : base(message)
    {
    }
}