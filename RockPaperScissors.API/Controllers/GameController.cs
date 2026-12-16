using Microsoft.AspNetCore.Mvc;

namespace RockPaperScissors.API.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class GameController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHello()
    {
        return Ok("Hello");
    }
}
