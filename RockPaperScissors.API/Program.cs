using RockPaperScissors.API.Services;

var builder = WebApplication.CreateBuilder(args);

// register setvices
builder.Services.AddControllers();

builder.Services.AddSingleton<IGameService, GameService>();
builder.Services.AddSingleton<IHmacService, HmacService>();
builder.Services.AddSingleton<IMoveNameGenerator, MoveNameGenerator>();
builder.Services.AddSingleton<GameRoundStore>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
