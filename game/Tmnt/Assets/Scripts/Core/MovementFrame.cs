using UnityEngine;

namespace Tmnt.Core
{
    /// <summary>
    /// Define o que significam "direita" e "profundidade" para o movimento do jogador.
    /// Cada zona de câmera pode fornecer o seu frame (inclusive em diagonal).
    /// Os dois vetores ficam no plano do chão (Y = 0) e normalizados.
    /// </summary>
    public readonly struct MovementFrame
    {
        public readonly Vector3 Right;
        public readonly Vector3 Depth;

        public MovementFrame(Vector3 right, Vector3 depth)
        {
            Right = Flatten(right);
            Depth = Flatten(depth);
        }

        /// <summary>Frame padrão: direita = eixo X do mundo, profundidade = eixo Z do mundo.</summary>
        public static MovementFrame Default => new MovementFrame(Vector3.right, Vector3.forward);

        /// <summary>Converte uma entrada 2D (x = lados, y = profundidade) em direção no mundo.</summary>
        public Vector3 ToWorld(Vector2 input)
        {
            return Right * input.x + Depth * input.y;
        }

        private static Vector3 Flatten(Vector3 v)
        {
            v.y = 0f;
            return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.zero;
        }
    }
}
