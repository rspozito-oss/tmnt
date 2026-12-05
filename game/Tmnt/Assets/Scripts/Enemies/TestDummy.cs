using System.Collections;
using Tmnt.Core;
using UnityEngine;

namespace Tmnt.Enemies
{
    /// <summary>
    /// Alvo de treino: tem vida, pisca ao levar dano e some ao chegar a zero.
    /// </summary>
    public sealed class TestDummy : MonoBehaviour, IDamageable, IHitStoppable, IHighlightable
    {
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private int maxHealth = 50;
        [SerializeField] private Color flashColor = Color.white;
        [SerializeField] private float flashSeconds = 0.1f;

        [Header("Brilho de alvo (provisório)")]
        [SerializeField] private Color glowColor = new Color(1f, 0.85f, 0.3f);
        [SerializeField] private float glowStrength = 1.5f;

        private Renderer _renderer;
        private Color _originalColor;
        private int _health;
        private Coroutine _flashRoutine;
        private Coroutine _shakeRoutine;
        private Vector3 _restPosition;

        private void Awake()
        {
            _health = maxHealth;
            _renderer = GetComponentInChildren<Renderer>();
            if (_renderer != null)
            {
                _originalColor = _renderer.material.color;
                _renderer.material.EnableKeyword("_EMISSION");
            }
        }

        /// <summary>Liga uma luz própria no material, de 0 (apagado) a 1 (máximo).</summary>
        public void SetHighlight(float intensity)
        {
            if (_renderer == null)
            {
                return;
            }

            _renderer.material.SetColor(EmissionColorId, glowColor * (intensity * glowStrength));
        }

        public void TakeDamage(int amount)
        {
            if (_health <= 0)
            {
                return;
            }

            _health -= amount;
            Debug.Log($"[Dummy] levou {amount} de dano, vida {Mathf.Max(0, _health)}/{maxHealth}", this);

            if (_health <= 0)
            {
                Destroy(gameObject);
                return;
            }

            if (_renderer != null)
            {
                if (_flashRoutine != null)
                {
                    StopCoroutine(_flashRoutine);
                }
                _flashRoutine = StartCoroutine(Flash());
            }
        }

        /// <summary>Enquanto congelado, o alvo treme no lugar (ainda não há animação para pausar).</summary>
        public void ApplyHitStop(float seconds)
        {
            if (_shakeRoutine != null)
            {
                StopCoroutine(_shakeRoutine);
                transform.position = _restPosition;
            }

            _restPosition = transform.position;
            _shakeRoutine = StartCoroutine(Shake(seconds));
        }

        private IEnumerator Shake(float seconds)
        {
            float end = Time.time + seconds;
            while (Time.time < end)
            {
                transform.position = _restPosition + Random.insideUnitSphere * 0.04f;
                yield return null;
            }

            transform.position = _restPosition;
            _shakeRoutine = null;
        }

        private IEnumerator Flash()
        {
            _renderer.material.color = flashColor;
            yield return new WaitForSeconds(flashSeconds);
            _renderer.material.color = _originalColor;
        }
    }
}
