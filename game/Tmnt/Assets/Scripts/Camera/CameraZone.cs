using Tmnt.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace Tmnt.Camera
{
    /// <summary>
    /// Um trecho da fase: uma área retangular no chão ligada a uma câmera virtual.
    /// A rotação (yaw) deste objeto define para onde fica a "profundidade" do movimento.
    /// A seta azul do Gizmo (seta para frente do objeto) mostra essa direção na Scene.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class CameraZone : MonoBehaviour
    {
        [Tooltip("Câmera virtual usada enquanto o jogador estiver nesta zona.")]
        [SerializeField] private CinemachineCamera virtualCamera;

        private BoxCollider _box;

        public CinemachineCamera VirtualCamera => virtualCamera;

        /// <summary>Frame de movimento desta zona: Right e Forward do próprio objeto, achatados no chão.</summary>
        public MovementFrame Frame => new MovementFrame(transform.right, transform.forward);

        private void Awake()
        {
            _box = GetComponent<BoxCollider>();
        }

        private void Reset()
        {
            // Roda ao adicionar o componente no Editor: a caixa só serve de forma, não de colisão.
            GetComponent<BoxCollider>().isTrigger = true;
        }

        /// <summary>Diz se o ponto está dentro da área da zona (ignora a altura).</summary>
        public bool Contains(Vector3 worldPosition)
        {
            Vector3 local = transform.InverseTransformPoint(worldPosition) - _box.center;
            Vector3 half = _box.size * 0.5f;
            return Mathf.Abs(local.x) <= half.x && Mathf.Abs(local.z) <= half.z;
        }

        private void OnDrawGizmos()
        {
            BoxCollider box = GetComponent<BoxCollider>();
            if (box == null)
            {
                return;
            }

            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.9f);
            Gizmos.DrawWireCube(box.center, box.size);
            Gizmos.DrawRay(box.center, Vector3.forward * (box.size.z * 0.5f));
        }
    }
}
