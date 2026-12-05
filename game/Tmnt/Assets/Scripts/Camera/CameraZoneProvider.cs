using Tmnt.Core;
using UnityEngine;

namespace Tmnt.Camera
{
    /// <summary>
    /// Descobre em qual zona o jogador está, ativa a câmera dela e informa o frame de movimento.
    /// Se o jogador sair de todas as zonas, a última continua valendo.
    /// </summary>
    public sealed class CameraZoneProvider : MonoBehaviour, IMovementFrameSource
    {
        private const int ActivePriority = 20;
        private const int InactivePriority = 10;

        [Tooltip("Quem a zona deve seguir (o jogador).")]
        [SerializeField] private Transform target;

        [Tooltip("Zonas da fase. Em sobreposição, vale a primeira da lista. A primeira também é a inicial.")]
        [SerializeField] private CameraZone[] zones;

        private CameraZone _current;

        private void Start()
        {
            if (zones == null || zones.Length == 0)
            {
                Debug.LogError("CameraZoneProvider precisa de pelo menos uma zona.", this);
                enabled = false;
                return;
            }

            Activate(Find(target.position) ?? zones[0]);
        }

        private void Update()
        {
            CameraZone found = Find(target.position);
            if (found != null && found != _current)
            {
                Activate(found);
            }
        }

        /// <summary>Frame da zona atual (ou do ponto dado, se ele estiver dentro de alguma zona).</summary>
        public MovementFrame GetFrame(Vector3 worldPosition)
        {
            CameraZone zone = Find(worldPosition) ?? _current;
            return zone != null ? zone.Frame : MovementFrame.Default;
        }

        private CameraZone Find(Vector3 position)
        {
            for (int i = 0; i < zones.Length; i++)
            {
                if (zones[i].Contains(position))
                {
                    return zones[i];
                }
            }
            return null;
        }

        private void Activate(CameraZone zone)
        {
            _current = zone;
            for (int i = 0; i < zones.Length; i++)
            {
                var priority = zones[i].VirtualCamera.Priority;
                priority.Enabled = true;
                priority.Value = zones[i] == zone ? ActivePriority : InactivePriority;
                zones[i].VirtualCamera.Priority = priority;
            }
        }
    }
}
