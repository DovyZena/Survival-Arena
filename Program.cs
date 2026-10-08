using MyGame.Hubs;
using System.Drawing;
using System.Drawing.Imaging;
using MyGame;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddSingleton<GameState>();
builder.Services.AddHostedService<GameTicker>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHub<GameHub>("/gameHub");

app.MapGet("/frame", (GameState state) =>
{
	var snap = state.GetSnapshot();
	using var bmp = new Bitmap(state.Width, state.Height);
	using var g = Graphics.FromImage(bmp);
	g.Clear(Color.White);
	using var font = new Font("Arial", 10, FontStyle.Bold);
	foreach (var a in snap.Abilities)
	{
		using var abilityBrush = new SolidBrush(AbilityColor(a.Name));
		g.FillEllipse(abilityBrush, a.X, a.Y, Map.AbilitySize, Map.AbilitySize);
		g.DrawString(a.Name[..1], font, Brushes.Black, a.X + 9, a.Y + 7);
	}
	foreach (var p in snap.Players)
	{
		using var brush = new SolidBrush(Color.FromName(p.Color));
		g.FillRectangle(brush, p.X, p.Y, 50, 50);
		if (p.Ability != null)
		{
			using var pen = new Pen(AbilityColor(p.Ability), 4);
			g.DrawRectangle(pen, p.X - 2, p.Y - 2, 54, 54);
			g.DrawString(p.Ability, font, Brushes.Black, p.X, p.Y - 18);
		}
	}
	using var ms = new MemoryStream();
	bmp.Save(ms, ImageFormat.Png);
	ms.Seek(0, SeekOrigin.Begin);
	return Results.File(ms.ToArray(), "image/png");
});

app.Run();

static Color AbilityColor(string name) => name switch
{
	"Speed Boost" => Color.Gold,
	"Shield" => Color.DeepSkyBlue,
	"Ghost" => Color.Gray,
	_ => Color.Black
};

