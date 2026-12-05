using UnityEngine;

namespace Tmnt.Core
{
    /// <summary>
    /// Converte a posição do mouse na tela em coisas do mundo: um ponto no chão
    /// ou o alvo clicado. Quem mira só conhece esta interface; quem sabe da câmera é a implementação.
    /// </summary>
    public interface IAimSource
    {
        /// <summary>
        /// Projeta o ponto da tela num plano horizontal na altura dada.
        /// Retorna false se não houver ponto válido (raio paralelo ao plano ou sem câmera).
        /// </summary>
        bool TryGetAimPoint(Vector2 screenPosition, float planeHeight, out Vector3 worldPoint);

        /// <summary>
        /// Procura um alvo que possa levar dano sob o ponteiro (o mais próximo da câmera).
        /// Retorna false se o ponteiro não estiver sobre nenhum alvo.
        /// </summary>
        bool TryPickTarget(Vector2 screenPosition, out IDamageable target, out Vector3 hitPoint);
    }
}
