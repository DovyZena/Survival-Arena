using System.Text.Json;

namespace MyGame.Rendering;

// Adapter: System.Text.Json is made to fit IFrameRenderer.
// The frame is sent as JSON and the browser draws it on a canvas.
public class JsonFrameRenderer : IFrameRenderer
{
	private static readonly JsonSerializerOptions Options = new()
	{
		// Snapshot classes use public fields, not properties
		IncludeFields = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	public byte[] RenderFrame(GameState.Snapshot snap, int width, int height)
	{
		var frame = new
		{
			Width = width,
			Height = height,
			snap.Players,
			snap.Abilities,
			snap.Walls,
			snap.Enemies
		};

		return JsonSerializer.SerializeToUtf8Bytes(frame, Options);
	}
}
