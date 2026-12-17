namespace RockPaperScissors.API.Models;

public class GameRound
{
    public Guid Id { get; set; }
    public GameConfiguration Configuration { get; set; } = new();
    public int ComputerMoveIndex { get; set; }
    public int? PlayerMoveIndex { get; set; }
    public byte[] SecretKey { get; set; } = [];
    public string Commitment { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}
