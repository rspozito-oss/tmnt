using UnityEngine;

namespace Tmnt.Combat
{
    /// <summary>
    /// Dados de um golpe. Fica num arquivo do projeto (ScriptableObject), não na cena:
    /// você ajusta os números no Inspector sem mexer em código.
    /// Um golpe tem três fases em sequência: preparação, ativo e recuperação.
    /// </summary>
    [CreateAssetMenu(fileName = "NovoGolpe", menuName = "Tmnt/Combat/Attack Data")]
    public sealed class AttackData : ScriptableObject
    {
        [Header("Identificação")]
        [SerializeField] private string displayName = "Golpe";

        [Header("Dano")]
        [SerializeField] private int damage = 10;

        [Header("Tempos (segundos)")]
        [Tooltip("Antes de acertar: o personagem arma o golpe. A hitbox ainda está desligada.")]
        [SerializeField] private float windupSeconds = 0.10f;

        [Tooltip("A hitbox fica ligada e pode acertar alvos.")]
        [SerializeField] private float activeSeconds = 0.10f;

        [Tooltip("Depois do golpe: o personagem fica vulnerável e ainda não pode agir.")]
        [SerializeField] private float recoverySeconds = 0.20f;

        [Header("Hitbox (relativa ao personagem)")]
        [Tooltip("Distância do centro da caixa até o personagem, para a frente.")]
        [SerializeField] private float reach = 1.2f;

        [Tooltip("Tamanho da caixa: x = largura, y = altura, z = comprimento.")]
        [SerializeField] private Vector3 hitboxSize = new Vector3(1.5f, 1.5f, 1.5f);

        [Header("Movimento")]
        [Tooltip("Velocidade (unidades/s) com que o personagem avança para a frente durante a preparação e o ativo. 0 = fica parado.")]
        [SerializeField] private float advanceSpeed = 1.5f;

        [Header("Impacto")]
        [Tooltip("Pausa curtíssima ao acertar. É o que dá peso ao golpe.")]
        [SerializeField] private float hitStopSeconds = 0.05f;

        public string DisplayName => displayName;
        public int Damage => damage;
        public float WindupSeconds => windupSeconds;
        public float ActiveSeconds => activeSeconds;
        public float RecoverySeconds => recoverySeconds;
        public float Reach => reach;
        public Vector3 HitboxSize => hitboxSize;
        public float AdvanceSpeed => advanceSpeed;
        public float HitStopSeconds => hitStopSeconds;

        /// <summary>Duração total do golpe, da preparação ao fim da recuperação.</summary>
        public float TotalSeconds => windupSeconds + activeSeconds + recoverySeconds;

        // O Unity chama isto no Editor ao mudar um valor: impede números sem sentido.
        private void OnValidate()
        {
            damage = Mathf.Max(0, damage);
            windupSeconds = Mathf.Max(0f, windupSeconds);
            activeSeconds = Mathf.Max(0.01f, activeSeconds);
            recoverySeconds = Mathf.Max(0f, recoverySeconds);
            advanceSpeed = Mathf.Max(0f, advanceSpeed);
            hitStopSeconds = Mathf.Max(0f, hitStopSeconds);
            hitboxSize = Vector3.Max(hitboxSize, new Vector3(0.1f, 0.1f, 0.1f));
        }
    }
}
