namespace Tmnt.Core
{
    /// <summary>
    /// Algo que pode brilhar para indicar que é o alvo do golpe.
    /// A intensidade vai de 0 (apagado) a 1 (brilho máximo).
    /// </summary>
    public interface IHighlightable
    {
        void SetHighlight(float intensity);
    }
}
