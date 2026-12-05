using System.Collections;
using Tmnt.Core;
using UnityEngine;

namespace Tmnt.Enemies
{
    /// <summary>
    /// Alvo de treino: tem vida, pisca ao levar dano e some ao chegar a zero.
    /// </summary>
    public sealed class TestDummy : MonoBehaviour, IDamageable
    {
        [SerializeField] private int maxHealth = 50;
        [SerializeField] private Color flashColor = Color.white;
        [SerializeField] private float flashSeconds = 0.1f;

        private Renderer _renderer;
        private Color _originalColor;
        private int _health;

        private void Awake()
        {
            _health = maxHealth;
            _renderer = GetComponentInChildren<Renderer>();
            if (_renderer != null)
            {
                _originalColor = _renderer.material.color;
            }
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
                StopAllCoroutines();
                StartCoroutine(Flash());
            }
        }

        private IEnumerator Flash()
        {
            _renderer.material.color = flashColor;
            yield return new WaitForSeconds(flashSeconds);
            _renderer.material.color = _originalColor;
        }
    }
}
