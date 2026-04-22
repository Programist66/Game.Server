namespace Game.Server;

internal class Program
{
    static async Task Main(string[] args)
    {
        var server = new GameServer(8888);
        await server.Start();
    }
}
