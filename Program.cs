using MyGame.Hubs;
using MyGame;
using MyGame.Events;
using MyGame.Rendering;
using Microsoft.AspNetCore.SignalR;

if (args.Length > 0 && args[0].Equals("--flyweight-benchmark", StringComparison.OrdinalIgnoreCase))
{
    var count = args.Length > 1 && int.TryParse(args[1], out var parsedCount) && parsedCount > 0
        ? parsedCount
        : 1_000_000;
    FlyweightBenchmark.Run(count);
    return;
}

if (args.Length > 0 && args[0].Equals("--proxy-benchmark", StringComparison.OrdinalIgnoreCase))
{
    var count = args.Length > 1 && int.TryParse(args[1], out var parsedCount) && parsedCount > 0
        ? parsedCount
        : 500_000;
    ProxyBenchmark.Run(count);
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddSingleton<GameState>();
builder.Services.AddHostedService<GameTicker>();
builder.Services.AddHostedService<TerminalCommandService>();
// Swap to SystemDrawingRenderer to get server-drawn PNG frames instead
builder.Services.AddSingleton<IFrameRenderer, JsonFrameRenderer>();

var app = builder.Build();

var lobby = Lobby.GetInstance();
var gameState = app.Services.GetRequiredService<GameState>();
var hub = app.Services.GetRequiredService<IHubContext<GameHub>>();
var manager = GameManager.GetInstance(lobby, gameState);
var scoreboard = new Scoreboard();
var mediator = new ConcreteGameMediator();
mediator.SetLobby(lobby);
mediator.SetScoreboard(scoreboard);
manager.SetMediator(mediator);

lobby.Attach(new LobbyBroadcaster(hub));
lobby.Attach(new GameStarter(lobby, manager, hub));
lobby.Attach(new LobbyLogger());

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
	OnPrepareResponse = context =>
	{
		if (context.File.Name is "index.html" or "game.js" or "style.css")
			context.Context.Response.Headers["Cache-Control"] = "no-cache";
	}
});

app.MapHub<GameHub>("/gameHub");

app.Run();
