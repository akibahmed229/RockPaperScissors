namespace RockPaperScissors.API.Dtos;

public class CreateRoundResponse
{
    public Guid RoundId { get; set; }
    public string Commitment { get; set; } = string.Empty;
    public List<string> Moves { get; set; } = [];
}
