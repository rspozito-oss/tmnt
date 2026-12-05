namespace Tmnt.Core
{
    /// <summary>
    /// Tudo que pode levar dano: inimigo, caixa quebrável, outro jogador.
    /// O combate só conhece esta interface.
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(int amount);
    }
}
