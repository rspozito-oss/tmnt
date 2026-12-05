using System.Collections.Generic;
using Tmnt.Core;
using UnityEngine;

namespace Tmnt.Camera
{
    /// <summary>
    /// Transforma a posição do mouse em coisas do mundo, usando a câmera principal
    /// (a que está valendo no momento, em qualquer zona):
    /// um ponto no chão (raio contra um plano) ou o alvo clicado (raio contra colliders).
    /// </summary>
    public sealed class PointerAim : MonoBehaviour, IAimSource
    {
        private const int BufferSize = 8;
        private const float MaxDistance = 200f;

        private readonly RaycastHit[] _hits = new RaycastHit[BufferSize];
        private readonly Dictionary<Collider, IDamageable> _ownerByCollider = new Dictionary<Collider, IDamageable>();
        private UnityEngine.Camera _camera;

        public bool TryGetAimPoint(Vector2 screenPosition, float planeHeight, out Vector3 worldPoint)
        {
            worldPoint = default;

            if (!EnsureCamera())
            {
                return false;
            }

            Ray ray = _camera.ScreenPointToRay(screenPosition);
            var plane = new Plane(Vector3.up, new Vector3(0f, planeHeight, 0f));

            if (!plane.Raycast(ray, out float distance))
            {
                return false;
            }

            worldPoint = ray.GetPoint(distance);
            return true;
        }

        public bool TryPickTarget(Vector2 screenPosition, out IDamageable target, out Vector3 hitPoint)
        {
            target = null;
            hitPoint = default;

            if (!EnsureCamera())
            {
                return false;
            }

            Ray ray = _camera.ScreenPointToRay(screenPosition);
            int count = Physics.RaycastNonAlloc(
                ray, _hits, MaxDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            // O raio pode passar pelo próprio jogador ou por cenário antes do alvo:
            // fica com o hit mais próximo que seja um IDamageable.
            float best = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (_hits[i].distance >= best)
                {
                    continue;
                }

                // Como o raio roda todo quadro (brilho do alvo), guarda de qual alvo cada
                // collider é, para não chamar GetComponentInParent a cada quadro.
                Collider hitCollider = _hits[i].collider;
                if (!_ownerByCollider.TryGetValue(hitCollider, out IDamageable candidate))
                {
                    candidate = hitCollider.GetComponentInParent<IDamageable>();
                    _ownerByCollider[hitCollider] = candidate;
                }

                if (candidate == null)
                {
                    continue;
                }

                best = _hits[i].distance;
                target = candidate;
                hitPoint = _hits[i].point;
            }

            return target != null;
        }

        private bool EnsureCamera()
        {
            if (_camera == null)
            {
                _camera = UnityEngine.Camera.main;
            }
            return _camera != null;
        }
    }
}
