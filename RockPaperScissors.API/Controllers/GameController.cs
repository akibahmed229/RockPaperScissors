using Microsoft.AspNetCore.Mvc;
using RockPaperScissors.API.Services;

namespace RockPaperScissors.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class GameController : ControllerBase
{
    private readonly GameService _gameService;
    private readonly HmacService _hmacService;

    public GameController(GameService gameService, HmacService hmacService)
    {
        _gameService = gameService;
        _hmacService = hmacService;
    }

    [HttpPost("round")]
    public IActionResult CreateRound()
    {
        return Ok("Hello");
    }

    [HttpPost("rounds/{roundId}/play")]
    public IActionResult PlayRound()
    {
        return Ok("Hello");
    }
}
