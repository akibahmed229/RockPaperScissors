using RockPaperScissors.API.Models;

namespace RockPaperScissors.API.Services;

public interface IGameService
{
    public bool IsValidConfiguration(GameConfiguration config);

    public int GenerateComputerMove(int numberOfMoves);

    public string CalculateResult(
            int playerIdx,
            int ComputerIdx,
            int numberOfMoves
            );
}

public class GameService : IGameService
{
    public bool IsValidConfiguration(GameConfiguration config)
    {
        int cnt = config.Moves.Count;

        if (config?.Moves == null || cnt < 3 || cnt % 2 == 0)
            return false;

        return config.Moves.TrueForAll(
                mv => !string.IsNullOrWhiteSpace(mv.Name)
                );
    }

    public int GenerateComputerMove(int numberOfMoves)
    {
        return Random.Shared.Next(numberOfMoves);
    }

    public string CalculateResult(
            int playerIdx,
            int ComputerIdx,
            int numberOfMoves
            )
    {
        /*
         * each moves beat prev half
         * each moves loses to the next half
         */
        if (numberOfMoves < 3 || numberOfMoves % 2 == 0)
            throw new ArgumentException("Invalid number of moves");
        if (playerIdx < 0 || playerIdx >= numberOfMoves || ComputerIdx < 0 || ComputerIdx >= numberOfMoves)
            throw new ArgumentException("Invalid move index");

        int diff = (ComputerIdx - playerIdx + numberOfMoves) % numberOfMoves;

        if (diff == 0)
            return "Draw";
        else if (diff > numberOfMoves / 2)
            return "Player Wins";
        else
            return "Computer Wins";
    }
}
