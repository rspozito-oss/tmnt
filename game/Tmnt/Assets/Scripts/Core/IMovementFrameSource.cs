using UnityEngine;

namespace Tmnt.Core
{
    /// <summary>
    /// Quem sabe dizer qual é o frame de movimento em uma posição do mundo.
    /// Mais tarde, as zonas de câmera (Tmnt.Camera) vão implementar esta interface.
    /// </summary>
    public interface IMovementFrameSource
    {
        MovementFrame GetFrame(Vector3 worldPosition);
    }
}
