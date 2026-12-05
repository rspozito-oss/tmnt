namespace Tmnt.Combat
{
    /// <summary>Em que ponto do golpe o personagem está.</summary>
    public enum AttackPhase
    {
        /// <summary>Sem golpe em andamento: o personagem está livre.</summary>
        None,

        /// <summary>Arma o golpe. A hitbox ainda está desligada.</summary>
        Windup,

        /// <summary>A hitbox está ligada e pode acertar alvos.</summary>
        Active,

        /// <summary>O golpe acabou, mas o personagem ainda não pode agir.</summary>
        Recovery
    }
}
