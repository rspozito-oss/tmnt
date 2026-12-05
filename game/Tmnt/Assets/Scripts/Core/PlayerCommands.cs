using UnityEngine;

namespace Tmnt.Core
{
    /// <summary>
    /// O que um jogador quer fazer neste quadro, independente do dispositivo.
    /// Teclado navega (Move); mouse ataca e aciona elementos.
    /// O mesmo formato serve para uma fonte remota (co-op online) no futuro.
    /// </summary>
    public struct PlayerCommands
    {
        /// <summary>Navegação: x = lados, y = profundidade. Magnitude entre 0 e 1.</summary>
        public Vector2 Move;

        /// <summary>Posição do ponteiro na tela, em pixels (para mirar e clicar em elementos).</summary>
        public Vector2 PointerScreenPosition;

        /// <summary>Ataque principal apertado neste quadro (botão esquerdo do mouse).</summary>
        public bool PrimaryAttackPressed;

        /// <summary>Ataque secundário apertado neste quadro (botão direito do mouse).</summary>
        public bool SecondaryAttackPressed;
    }
}
