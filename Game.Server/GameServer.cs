using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace Game.Server;

public class GameServer
{
    private const int BoardSize = 25;
    private readonly TcpListener _listener;
    private readonly List<ClientHandler> _clients = new();
    private readonly GameStateDto _state = new();
    private readonly object _lock = new();

    public GameServer(int port)
    {
        _listener = new TcpListener(IPAddress.Any, port);
        _state.Board = [.. Enumerable.Range(0, BoardSize).Select(_ => new int[BoardSize])];
        _state.Status = "Waiting";
    }

    public async Task Start()
    {
        _listener.Start();
        Console.WriteLine($"[SERVER] Ожидание игроков на порту 8888...");

        while (_clients.Count < 2)
        {
            var tcpClient = await _listener.AcceptTcpClientAsync();
            var handler = new ClientHandler(tcpClient, this);
            _clients.Add(handler);
            _ = handler.Listen();

            Console.WriteLine($"[SERVER] Игрок {_clients.Count} подключился.");
            BroadcastState();
        }

        lock (_lock)
        {
            _state.Status = "Playing";
        }
        BroadcastState();

        Console.WriteLine("[SERVER] Игра в процессе. Нажмите Ctrl+C для принудительной остановки.");
        await Task.Delay(-1);
    }

    public void ProcessMessage(string json, ClientHandler sender)
    {
        lock (_lock)
        {
            try
            {
                var message = JsonSerializer.Deserialize<GameMessage>(json);
                if (message == null || message.Payload == null) return;

                var action = JsonSerializer.Deserialize<PlayerActionDto>((JsonElement)message.Payload);
                if (action == null) return;

                switch (message.Type)
                {
                    case MessageTypes.Join:
                        HandleJoin(action, sender);
                        break;
                    case MessageTypes.Move:
                        HandleMove(action, sender);
                        break;
                    case MessageTypes.Chat:
                        HandleChat(action, sender);
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Ошибка обработки сообщения: {ex.Message}");
            }
        }
    }

    private void HandleJoin(PlayerActionDto action, ClientHandler sender)
    {
        if (sender == _clients[0]) _state.PlayerXName = action.Name ?? "Крестик";
        else _state.PlayerOName = action.Name ?? "Нолик";

        if (!string.IsNullOrEmpty(_state.PlayerXName) && !string.IsNullOrEmpty(_state.PlayerOName))
        {
            _state.Status = "Playing";
            _state.IsXTurn = true;
        }
        BroadcastState();
    }

    private void HandleChat(PlayerActionDto action, ClientHandler sender)
    {
        string senderName = (sender == _clients[0]) ? _state.PlayerXName : _state.PlayerOName;
        _state.ChatHistory.Add($"{senderName}: {action.Text}");
        BroadcastState();
    }

    private void HandleMove(PlayerActionDto action, ClientHandler sender)
    {
        if (_state.Status != "Playing") return;

        bool isSenderX = (sender == _clients[0]);
        if (isSenderX != _state.IsXTurn) return;

        int x = action.X ?? -1;
        int y = action.Y ?? -1;

        if (x >= 0 && x < BoardSize && y >= 0 && y < BoardSize && _state.Board[y][x] == 0)
        {
            _state.Board[y][x] = isSenderX ? 1 : 2;

            if (CheckWin(x, y))
            {
                _state.Status = isSenderX ? "WinX" : "WinO";
                BroadcastState();
                FinishGame();
            }
            else if (IsBoardFull())
            {
                _state.Status = "Draw";
                BroadcastState();
                FinishGame();
            }
            else
            {
                _state.IsXTurn = !_state.IsXTurn;
                BroadcastState();
            }
        }
    }

    private bool CheckWin(int x, int y)
    {
        int target = _state.Board[y][x];
        int[][] directions = {
            new[] { 1, 0 },  // Горизонталь
            new[] { 0, 1 },  // Вертикаль
            new[] { 1, 1 },  // Диагональ \
            new[] { 1, -1 }  // Диагональ /
        };

        foreach (var dir in directions)
        {
            int count = 1;
            count += CountSteps(x, y, dir[0], dir[1], target);
            count += CountSteps(x, y, -dir[0], -dir[1], target);
            if (count >= 5) return true;
        }
        return false;
    }

    private int CountSteps(int x, int y, int dx, int dy, int target)
    {
        int count = 0;
        for (int i = 1; i < 5; i++)
        {
            int nx = x + dx * i;
            int ny = y + dy * i;
            if (nx >= 0 && nx < BoardSize && ny >= 0 && ny < BoardSize && _state.Board[ny][nx] == target)
                count++;
            else break;
        }
        return count;
    }

    private bool IsBoardFull() => _state.Board.All(row => row.All(cell => cell != 0));

    private void BroadcastState()
    {
        var response = new { type = MessageTypes.Update, payload = _state };
        string json = JsonSerializer.Serialize(response) + "\n";
        foreach (var client in _clients) client.Send(json);
    }

    private void FinishGame()
    {
        Console.WriteLine($"[SERVER] Игра окончена со статусом: {_state.Status}. Завершение работы...");
        Task.Delay(2000).ContinueWith(_ => Environment.Exit(0));
    }
}
