using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Game.Server;
public class ClientHandler
{
    private readonly TcpClient _tcpClient;
    private readonly GameServer _server;
    private readonly NetworkStream _stream;

    public ClientHandler(TcpClient tcpClient, GameServer server)
    {
        _tcpClient = tcpClient;
        _server = server;
        _stream = tcpClient.GetStream();
    }

    public async Task Listen()
    {
        using var reader = new StreamReader(_stream, Encoding.UTF8);
        try
        {
            while (true)
            {
                var line = await reader.ReadLineAsync();
                if (line == null) break;
                _server.ProcessMessage(line, this);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[CLIENT] Соединение потеряно: {ex.Message}");
        }
        finally
        {
            _tcpClient.Close();
        }
    }

    public void Send(string message)
    {
        try
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            _stream.Write(data, 0, data.Length);
        }
        catch {  }
    }
}
