using Microsoft.AspNetCore.Mvc;
using RockPaperScissors.API.Dtos;
using RockPaperScissors.API.Models;
using RockPaperScissors.API.Services;

namespace RockPaperScissors.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class GameController : ControllerBase
{
    private readonly IGameService _gameService;
    private readonly IHmacService _hmacService;
    private readonly GameRoundStore _roundStore;

    public GameController(
        IGameService gameService,
        IHmacService hmacService,
        GameRoundStore roundStore
    )
    {
        _gameService = gameService;
        _hmacService = hmacService;
        _roundStore = roundStore;
    }

    [HttpPost("rounds")]
    public IActionResult CreateRound([FromBody] CreateRoundRequest request)
    {
        if (request.Moves == null) return BadRequest("Moves can't be null");

        var configuration = new GameConfiguration
        {
            Moves = request.Moves.Select((name, index) => new Move
            {
                Id = index,
                Name = name?.Trim() ?? string.Empty
            }).ToList()
        };

        if (!_gameService.IsValidConfiguration(configuration))
            return BadRequest("Invalid game configuration");

        Guid roundId = Guid.NewGuid();

        int computerMoveIdx = _gameService.GenerateComputerMove(configuration.Moves.Count);

        byte[] secretKey = _hmacService.GenerateSecretKey();

        string commitment = _hmacService.CreateCommitment(
                secretKey,
                roundId,
                configuration,
                computerMoveIdx);

        var round = new GameRound
        {
            Id = roundId,
            Configuration = configuration,
            ComputerMoveIndex = computerMoveIdx,
            SecretKey = secretKey,
            Commitment = commitment,
            IsCompleted = false
        };

        if (!_roundStore.TryAdd(round))
            return StatusCode(500, "Failed to create game round");

        var response = new CreateRoundResponse
        {
            RoundId = roundId,
            Commitment = commitment,
            Moves = configuration.Moves
                    .Select(move => move.Name)
                    .ToList()
        };

        return Ok(response);
    }

    [HttpPost("rounds/{roundId:guid}/play")]
    public IActionResult PlayRound(Guid roundId, [FromBody] PlayRoundRequest request)
    {
        if (!_roundStore.TryGet(roundId, out var round) || round == null)
            return NotFound("Game round not found or already played!");

        int numberOfMoves = round.Configuration.Moves.Count;

        if (request.PlayerMoveIndex < 0 || request.PlayerMoveIndex >= numberOfMoves)
            return BadRequest("Invalid player move index");

        if (!_roundStore.TryRemove(roundId, out var claimedRound) || claimedRound == null)
            return Conflict("This round has already been played");

        int playerMoveIndex = request.PlayerMoveIndex;

        string result = _gameService.CalculateResult(
                playerMoveIndex,
                claimedRound.ComputerMoveIndex,
                numberOfMoves);

        claimedRound.PlayerMoveIndex = playerMoveIndex;
        claimedRound.IsCompleted = true;

        var response = new PlayRoundResponse
        {
            Result = result,
            PlayerMoveIndex = playerMoveIndex,
            ComputerMoveIndex = claimedRound.ComputerMoveIndex,
            Moves = claimedRound.Configuration.Moves.Select(move => move.Name).ToList(),
            Secretey = Convert.ToHexString(claimedRound.SecretKey).ToLowerInvariant(),
            Commitment = claimedRound.Commitment
        };

        return Ok(response);
    }
}
