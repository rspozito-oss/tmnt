using System.Collections.Generic;
using Tmnt.Core;
using UnityEngine;

namespace Tmnt.Combat
{
    /// <summary>
    /// Causa o dano do golpe na fase Ativo. Dois caminhos:
    /// - Alvo clicado: só ele leva dano, e o nível de proximidade decide se acerta e com que força.
    /// - Clique no chão: a caixa à frente do personagem acha os alvos; cada um leva dano uma vez.
    /// O centro da caixa fica a "reach" metros à frente da posição do objeto.
    /// </summary>
    [RequireComponent(typeof(AttackExecutor))]
    public sealed class AttackHitbox : MonoBehaviour
    {
        private const int BufferSize = 16;

        [SerializeField] private LayerMask targetLayers = ~0;

        private readonly Collider[] _buffer = new Collider[BufferSize];
        private readonly HashSet<Collider> _checkedColliders = new HashSet<Collider>();
        private readonly HashSet<IDamageable> _alreadyHit = new HashSet<IDamageable>();

        private AttackExecutor _executor;

        private void Awake()
        {
            _executor = GetComponent<AttackExecutor>();
        }

        private void OnEnable()
        {
            _executor.PhaseChanged += OnPhaseChanged;
        }

        private void OnDisable()
        {
            _executor.PhaseChanged -= OnPhaseChanged;
        }

        private void OnPhaseChanged(AttackPhase phase)
        {
            // Novo golpe: esquece quem foi atingido no anterior.
            if (phase == AttackPhase.Windup)
            {
                _checkedColliders.Clear();
                _alreadyHit.Clear();
            }
        }

        private void Update()
        {
            if (_executor.Phase != AttackPhase.Active)
            {
                return;
            }

            AttackData attack = _executor.Attack;
            IDamageable clicked = _executor.ClickedTarget;

            if (clicked != null)
            {
                HitClicked(attack, clicked);
            }
            else
            {
                HitInBox(attack);
            }
        }

        private void HitClicked(AttackData attack, IDamageable clicked)
        {
            if (!_alreadyHit.Add(clicked))
            {
                return;
            }

            float scale = attack.DamageScaleFor(_executor.ClickedLevel);
            if (scale <= 0f)
            {
                return; // longe demais: o golpe sai, mas não acerta.
            }

            clicked.TakeDamage(Mathf.RoundToInt(attack.Damage * scale));
            ApplyHitStop(attack, clicked as IHitStoppable);
        }

        private void HitInBox(AttackData attack)
        {
            int count = Physics.OverlapBoxNonAlloc(
                BoxCenter(attack),
                attack.HitboxSize * 0.5f,
                _buffer,
                transform.rotation,
                targetLayers,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                Collider other = _buffer[i];

                // Cada collider é analisado uma vez por golpe (evita GetComponent a todo quadro).
                if (other.transform.IsChildOf(transform) || !_checkedColliders.Add(other))
                {
                    continue;
                }

                IDamageable target = other.GetComponentInParent<IDamageable>();
                if (target != null && _alreadyHit.Add(target))
                {
                    // Pega o IHitStoppable antes do dano: o alvo pode ser destruído por ele.
                    IHitStoppable stoppable = other.GetComponentInParent<IHitStoppable>();

                    target.TakeDamage(attack.Damage);
                    ApplyHitStop(attack, stoppable);
                }
            }
        }

        private void ApplyHitStop(AttackData attack, IHitStoppable stoppable)
        {
            if (attack.HitStopSeconds <= 0f)
            {
                return;
            }

            stoppable?.ApplyHitStop(attack.HitStopSeconds);
            _executor.ApplyHitStop(attack.HitStopSeconds);
        }

        private Vector3 BoxCenter(AttackData attack)
        {
            return transform.position + transform.forward * attack.Reach;
        }

        // Desenha a caixa na Scene (vale para golpes clicados no chão): vermelha no ativo, amarela no resto.
        private void OnDrawGizmos()
        {
            AttackExecutor executor = GetComponent<AttackExecutor>();
            if (executor == null || executor.Attack == null)
            {
                return;
            }

            AttackData attack = executor.Attack;
            Gizmos.matrix = Matrix4x4.TRS(BoxCenter(attack), transform.rotation, Vector3.one);
            Gizmos.color = executor.Phase == AttackPhase.Active ? Color.red : new Color(1f, 0.9f, 0.2f, 0.6f);
            Gizmos.DrawWireCube(Vector3.zero, attack.HitboxSize);
        }
    }
}
