namespace Game.Server;

public enum CellState 
{
    Empty,
    X,
    O 
}
public enum GameStatus 
{ 
    Waiting, 
    Playing, 
    WinX, 
    WinO, 
    Draw 
}

public class GameState
{
    public int[][] Board { get; set; } = Enumerable.Range(0, 25).Select(_ => new int[25]).ToArray();
    public string PlayerXName { get; set; } = "";
    public string PlayerOName { get; set; } = "";
    public bool IsXTurn { get; set; } = true;
    public GameStatus Status { get; set; } = GameStatus.Waiting;
    public List<string> ChatHistory { get; set; } = new();
}
