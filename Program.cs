using MyGame.Hubs;
using MyGame;
using MyGame.Rendering;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddSingleton<GameState>();
builder.Services.AddHostedService<GameTicker>();
builder.Services.AddSingleton<IFrameRenderer, SystemDrawingRenderer>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHub<GameHub>("/gameHub");

app.MapGet("/frame", (GameState state, IFrameRenderer renderer) =>
{
	var snap = state.GetSnapshot();
	var png = renderer.RenderFrame(snap, state.Width, state.Height);
	return Results.File(png, "image/png");
});

app.Run();
