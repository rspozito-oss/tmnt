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
    public sealed class AttackExecutor : MonoBehaviour
    {
        [SerializeField] private AttackData attack;

        private IPlayerInputSource _input;
        private LaneMover _mover;
        private Vector3 _advanceDirection;
        private float _timer;

        public AttackPhase Phase { get; private set; } = AttackPhase.None;

        /// <summary>Golpe configurado neste executor.</summary>
        public AttackData Attack => attack;

        /// <summary>Disparado a cada mudança de fase (inclusive ao voltar para None).</summary>
        public event Action<AttackPhase> PhaseChanged;

        private void Awake()
        {
            _input = GetComponent<IPlayerInputSource>();
            _mover = GetComponent<LaneMover>();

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
            if (Phase != AttackPhase.None)
            {
                Phase = AttackPhase.None;
                _mover.ClearActionMotion();
            }
        }

        private void Begin()
        {
            _timer = 0f;
            _advanceDirection = transform.forward;
            _advanceDirection.y = 0f;
            SetPhase(AttackPhase.Windup);
        }

        private void SetPhase(AttackPhase phase)
        {
            Phase = phase;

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

            PhaseChanged?.Invoke(phase);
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
