namespace MyGame.Rendering;

public interface IFrameRenderer
{
	byte[] RenderFrame(GameState.Snapshot snap, int width, int height);
}
