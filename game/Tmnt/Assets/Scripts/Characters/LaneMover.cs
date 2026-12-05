using Tmnt.Core;
using UnityEngine;

namespace Tmnt.Characters
{
    /// <summary>
    /// Move o personagem pelo chão seguindo o frame de movimento atual.
    /// Lê comandos de qualquer IPlayerInputSource que esteja no mesmo objeto.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class LaneMover : MonoBehaviour
    {
        [SerializeField] private float speed = 5f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float turnSpeedDegreesPerSecond = 720f;

        [Tooltip("Opcional: arraste aqui o objeto com CameraZoneProvider (ou outro IMovementFrameSource).")]
        [SerializeField] private MonoBehaviour frameSourceComponent;

        private CharacterController _controller;
        private IPlayerInputSource _input;
        private IMovementFrameSource _frameSource;
        private float _verticalVelocity;

        /// <summary>Define quem decide o frame de movimento (zona de câmera). Sem isso, usa o padrão.</summary>
        public void SetFrameSource(IMovementFrameSource frameSource)
        {
            _frameSource = frameSource;
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<IPlayerInputSource>();

            if (frameSourceComponent is IMovementFrameSource source)
            {
                _frameSource = source;
            }
            else if (frameSourceComponent != null)
            {
                Debug.LogError("O componente em Frame Source Component não implementa IMovementFrameSource.", this);
            }

            if (_input == null)
            {
                Debug.LogError("LaneMover precisa de um componente que implemente IPlayerInputSource no mesmo objeto.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            PlayerCommands commands = _input.Read();
            MovementFrame frame = _frameSource != null
                ? _frameSource.GetFrame(transform.position)
                : MovementFrame.Default;

            Vector3 horizontal = frame.ToWorld(commands.Move) * speed;

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            _verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = horizontal;
            velocity.y = _verticalVelocity;
            _controller.Move(velocity * Time.deltaTime);

            FaceDirection(horizontal);
        }

        private void FaceDirection(Vector3 horizontal)
        {
            if (horizontal.sqrMagnitude < 0.01f)
            {
                return;
            }

            Quaternion target = Quaternion.LookRotation(horizontal, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, target, turnSpeedDegreesPerSecond * Time.deltaTime);
        }
    }
}
