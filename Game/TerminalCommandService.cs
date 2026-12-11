using Microsoft.Extensions.Hosting;

namespace MyGame;

public sealed class TerminalCommandService : BackgroundService
{
    private readonly GameState gameState;

    public TerminalCommandService(GameState gameState) => this.gameState = gameState;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Console input may block synchronously on some hosts; yield so this hosted
        // service never holds up Kestrel startup while waiting for terminal input.
        await Task.Yield();
        if (stoppingToken.IsCancellationRequested) return;
        Console.WriteLine("Test Lab terminal commands are available while a Test Lab game is running. Type /help for commands.");
        while (!stoppingToken.IsCancellationRequested)
        {
            string? line;
            try
            {
                line = await Console.In.ReadLineAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            if (line == null) break;
            if (string.IsNullOrWhiteSpace(line)) continue;

            var result = gameState.ExecuteTerminalMapCommand(line);
            Console.WriteLine(result);
        }
    }
}
