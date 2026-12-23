using System.Collections.Concurrent;
using RockPaperScissors.API.Models;

namespace RockPaperScissors.API.Services;

public class GameRoundStore
{
    private readonly ConcurrentDictionary<Guid, GameRound> _rounds = new();

    public bool TryAdd(GameRound round)
    {
        return _rounds.TryAdd(round.Id, round);
    }

    public bool TryGet(Guid roundId, out GameRound? round)
    {
        return _rounds.TryGetValue(roundId, out round);
    }

    public bool TryRemove(Guid roundId, out GameRound? round)
    {
        return _rounds.TryRemove(roundId, out round);
    }
}
