namespace Tmnt.Core
{
    /// <summary>
    /// Algo que pode congelar por alguns instantes ao acertar ou ser acertado (hit stop).
    /// Cada personagem congela sozinho; o tempo do mundo não para, o que serve ao co-op.
    /// </summary>
    public interface IHitStoppable
    {
        void ApplyHitStop(float seconds);
    }
}
