using Tmnt.Core;
using UnityEngine;

namespace Tmnt.Combat
{
    /// <summary>
    /// Faz o alvo sob o mouse brilhar. A intensidade é o nível de proximidade (1 a 10) dividido por 10:
    /// quanto mais perto, mais forte. Usa a mesma conta do clique, então o brilho mostra o que o golpe fará.
    /// </summary>
    [RequireComponent(typeof(AttackExecutor))]
    public sealed class TargetHoverHighlighter : MonoBehaviour
    {
        [Tooltip("Objeto com PointerAim (ou outro IAimSource).")]
        [SerializeField] private MonoBehaviour aimSourceComponent;

        private IAimSource _aim;
        private IPlayerInputSource _input;
        private AttackExecutor _executor;
        private IHighlightable _current;
        private float _currentIntensity;

        private void Awake()
        {
            _input = GetComponent<IPlayerInputSource>();
            _executor = GetComponent<AttackExecutor>();
            _aim = aimSourceComponent as IAimSource;

            if (_input == null || _aim == null)
            {
                Debug.LogError("TargetHoverHighlighter precisa de um IPlayerInputSource no mesmo objeto e de um Aim Source Component que implemente IAimSource.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            IHighlightable next = null;
            float intensity = 0f;

            Vector2 pointer = _input.Read().PointerScreenPosition;
            if (_aim.TryPickTarget(pointer, out IDamageable target, out Vector3 point))
            {
                next = target as IHighlightable;
                if (next != null)
                {
                    int level = _executor.Attack.LevelFor(transform.position, point);
                    intensity = level / (float)AttackData.MaxLevel;
                }
            }

            if (next != _current)
            {
                _current?.SetHighlight(0f);
                _current = next;
                _currentIntensity = -1f; // força a atualização abaixo
            }

            if (_current != null && !Mathf.Approximately(intensity, _currentIntensity))
            {
                _currentIntensity = intensity;
                _current.SetHighlight(intensity);
            }
        }

        private void OnDisable()
        {
            _current?.SetHighlight(0f);
            _current = null;
        }
    }
}
