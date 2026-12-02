using System.Drawing;
using System.Drawing.Imaging;

namespace MyGame.Rendering;

public class SystemDrawingRenderer : IFrameRenderer
{
	public byte[] RenderFrame(GameState.Snapshot snap, int width, int height)
	{
		using var bmp = new Bitmap(width, height);
		using var g = Graphics.FromImage(bmp);
		g.Clear(Color.White);
		using var font = new Font("Arial", 10, FontStyle.Bold);

		using (var wallBrush = new SolidBrush(Color.DimGray))
		{
			foreach (var wall in snap.Walls)
			{
				if (wall.IsRound)
					g.FillEllipse(wallBrush, wall.X, wall.Y, wall.Width, wall.Height);
				else
					g.FillRectangle(wallBrush, wall.X, wall.Y, wall.Width, wall.Height);
			}
		}

		foreach (var a in snap.Abilities)
		{
			using var abilityBrush = new SolidBrush(AbilityColor(a.Name));
			g.FillEllipse(abilityBrush, a.X, a.Y, Map.AbilitySize, Map.AbilitySize);
			g.DrawString(a.Name[..1], font, Brushes.Black, a.X + 9, a.Y + 7);
		}

		foreach (var p in snap.Players)
		{
			if (p.Health <= 0)
				continue;

			using var brush = new SolidBrush(Color.FromName(p.Skin));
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
		return ms.ToArray();
	}

	private static Color AbilityColor(string name) => name switch
	{
		"Speed Boost" => Color.Gold,
		"Shield" => Color.DeepSkyBlue,
		"Ghost" => Color.Gray,
		_ => Color.Black
	};
}
