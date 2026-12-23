namespace RockPaperScissors.API.Services;

public interface IMoveNameGenerator
{
    List<string> Generate(int count);
}


public class MoveNameGenerator : IMoveNameGenerator
{
    private static readonly List<string> DefaultMoves =
  [
      "Rock",
        "Paper",
        "Scissors",
        "Lizard",
        "Spock",
        "Fire",
        "Water",
        "Air",
        "Sponge"
  ];

    public List<string> Generate(int count)
    {
        if (count < 3 || count % 2 == 0)
            throw new ArgumentException(
              "The number of moves must be an odd number greater than or equal to 3.",
              nameof(count)
          );

        return DefaultMoves.Take(count).ToList();
    }
}
