namespace Tmnt.Core
{
    /// <summary>
    /// Qualquer origem de comandos de um jogador: teclado e mouse, controle ou rede.
    /// Quem consome (movimento, combate) só conhece esta interface.
    /// </summary>
    public interface IPlayerInputSource
    {
        PlayerCommands Read();
    }
}
