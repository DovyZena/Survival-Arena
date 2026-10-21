using MyGame.Hubs;
using MyGame;
using MyGame.Events;
using MyGame.Rendering;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddSingleton<GameState>();
builder.Services.AddHostedService<GameTicker>();
builder.Services.AddSingleton<IFrameRenderer, SystemDrawingRenderer>();

var app = builder.Build();

var lobby = Lobby.GetInstance();
var gameState = app.Services.GetRequiredService<GameState>();
var hub = app.Services.GetRequiredService<IHubContext<GameHub>>();
var manager = GameManager.GetInstance(lobby, gameState);

lobby.Attach(new LobbyBroadcaster(hub));
lobby.Attach(new GameStarter(lobby, manager, hub));
lobby.Attach(new LobbyLogger());

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
	OnPrepareResponse = context =>
	{
		if (context.File.Name is "index.html" or "game.js")
			context.Context.Response.Headers["Cache-Control"] = "no-cache";
	}
});

app.MapHub<GameHub>("/gameHub");

app.MapGet("/frame", (GameState state, IFrameRenderer renderer) =>
{
	var snap = state.GetSnapshot();
	var png = renderer.RenderFrame(snap, state.Width, state.Height);
	return Results.File(png, "image/png");
});

app.Run();
