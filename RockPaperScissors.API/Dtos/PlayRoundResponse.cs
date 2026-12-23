namespace RockPaperScissors.API.Dtos;

public class PlayRoundResponse
{
    public string Result { get; set; } = string.Empty;
    public int PlayerMoveIndex { get; set; }
    public int ComputerMoveIndex { get; set; }
    public List<string> Moves { get; set; } = [];
    public string Secretey { get; set; } = string.Empty;
    public string Commitment { get; set; } = string.Empty;
}
