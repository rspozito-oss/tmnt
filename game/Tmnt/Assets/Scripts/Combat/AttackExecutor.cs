using System;
using Tmnt.Characters;
using Tmnt.Core;
using UnityEngine;

namespace Tmnt.Combat
{
    /// <summary>
    /// Executa um golpe: lê o ataque principal, percorre as fases pelo tempo
    /// e avisa cada mudança de fase por evento. Durante o golpe, empurra o
    /// personagem para a frente (avanço) pelo LaneMover.
    /// </summary>
    [RequireComponent(typeof(LaneMover))]
    public sealed class AttackExecutor : MonoBehaviour, IHitStoppable
    {
        [SerializeField] private AttackData attack;

        [Tooltip("Opcional: objeto com PointerAim (ou outro IAimSource). Sem ele, o golpe vai para a frente.")]
        [SerializeField] private MonoBehaviour aimSourceComponent;

        private IPlayerInputSource _input;
        private IAimSource _aim;
        private LaneMover _mover;
        private Vector3 _advanceDirection;
        private float _timer;
        private float _frozenUntil;
        private bool _wasFrozen;

        public AttackPhase Phase { get; private set; } = AttackPhase.None;

        /// <summary>Golpe configurado neste executor.</summary>
        public AttackData Attack => attack;

        /// <summary>Alvo clicado neste golpe. Se não for nulo, só ele pode levar dano.</summary>
        public IDamageable ClickedTarget { get; private set; }

        /// <summary>Nível de proximidade (0 a 10) do alvo clicado, medido no instante do clique.</summary>
        public int ClickedLevel { get; private set; }

        /// <summary>Disparado a cada mudança de fase (inclusive ao voltar para None).</summary>
        public event Action<AttackPhase> PhaseChanged;

        private void Awake()
        {
            _input = GetComponent<IPlayerInputSource>();
            _mover = GetComponent<LaneMover>();

            if (aimSourceComponent is IAimSource aim)
            {
                _aim = aim;
            }
            else if (aimSourceComponent != null)
            {
                Debug.LogError("O componente em Aim Source Component não implementa IAimSource.", this);
            }
            else
            {
                Debug.LogWarning("AttackExecutor sem Aim Source Component: o golpe não segue o mouse.", this);
            }

            if (_input == null || attack == null)
            {
                Debug.LogError("AttackExecutor precisa de um IPlayerInputSource no mesmo objeto e de um Attack Data.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            if (Phase == AttackPhase.None)
            {
                if (_input.Read().PrimaryAttackPressed)
                {
                    Begin();
                }
                return;
            }

            // Hit stop: o relógio do golpe para e o personagem fica parado.
            if (Time.time < _frozenUntil)
            {
                _wasFrozen = true;
                _mover.SetActionMotion(Vector3.zero);
                return;
            }

            if (_wasFrozen)
            {
                _wasFrozen = false;
                ApplyMotion(Phase);
            }

            _timer += Time.deltaTime;

            // "while" porque um quadro longo pode atravessar mais de uma fase.
            while (Phase != AttackPhase.None && _timer >= DurationOf(Phase))
            {
                _timer -= DurationOf(Phase);
                SetPhase(NextOf(Phase));
            }
        }

        private void OnDisable()
        {
            // Se o componente for desligado no meio do golpe, devolve o controle ao jogador.
            _frozenUntil = 0f;
            _wasFrozen = false;
            if (Phase != AttackPhase.None)
            {
                Phase = AttackPhase.None;
                _mover.ClearActionMotion();
            }
        }

        private void Begin()
        {
            _timer = 0f;
            _advanceDirection = ResolveAim(out IDamageable clicked, out int level);
            ClickedTarget = clicked;
            ClickedLevel = level;

            // Vira na hora para a direção do golpe (estilo arcade) e a trava até o fim.
            transform.rotation = Quaternion.LookRotation(_advanceDirection, Vector3.up);
            SetPhase(AttackPhase.Windup);
        }

        /// <summary>
        /// Direção do golpe e alvo clicado. Se o mouse está sobre um alvo, vira para o ponto
        /// clicado nele; se está no chão, vira para esse ponto; sem mira válida, para a frente.
        /// </summary>
        private Vector3 ResolveAim(out IDamageable clicked, out int level)
        {
            clicked = null;
            level = 0;

            Vector3 forward = transform.forward;
            forward.y = 0f;
            forward = forward.sqrMagnitude > 1e-6f ? forward.normalized : Vector3.forward;

            if (_aim == null)
            {
                return forward;
            }

            Vector2 pointer = _input.Read().PointerScreenPosition;
            Vector3 point;

            if (_aim.TryPickTarget(pointer, out IDamageable target, out Vector3 targetPoint))
            {
                clicked = target;
                point = targetPoint;
                level = attack.LevelFor(transform.position, targetPoint);
            }
            else if (!_aim.TryGetAimPoint(pointer, transform.position.y, out point))
            {
                Debug.LogWarning("Mira sem ponto válido (há uma câmera com a tag MainCamera?). Golpe para a frente.", this);
                return forward;
            }

            Vector3 toPoint = point - transform.position;
            toPoint.y = 0f;

            // Mouse praticamente em cima do personagem: mantém a direção atual.
            return toPoint.sqrMagnitude > 0.01f ? toPoint.normalized : forward;
        }

        private void SetPhase(AttackPhase phase)
        {
            Phase = phase;

            ApplyMotion(phase);
            PhaseChanged?.Invoke(phase);
        }

        private void ApplyMotion(AttackPhase phase)
        {
            switch (phase)
            {
                case AttackPhase.Windup:
                case AttackPhase.Active:
                    _mover.SetActionMotion(_advanceDirection * attack.AdvanceSpeed);
                    break;
                case AttackPhase.Recovery:
                    _mover.SetActionMotion(Vector3.zero);
                    break;
                default:
                    _mover.ClearActionMotion();
                    break;
            }
        }

        /// <summary>Congela o golpe por alguns segundos (só vale se houver golpe em andamento).</summary>
        public void ApplyHitStop(float seconds)
        {
            if (Phase == AttackPhase.None)
            {
                return;
            }

            _frozenUntil = Mathf.Max(_frozenUntil, Time.time + seconds);
        }

        private float DurationOf(AttackPhase phase)
        {
            switch (phase)
            {
                case AttackPhase.Windup: return attack.WindupSeconds;
                case AttackPhase.Active: return attack.ActiveSeconds;
                default: return attack.RecoverySeconds;
            }
        }

        private static AttackPhase NextOf(AttackPhase phase)
        {
            switch (phase)
            {
                case AttackPhase.Windup: return AttackPhase.Active;
                case AttackPhase.Active: return AttackPhase.Recovery;
                default: return AttackPhase.None;
            }
        }
    }
}
