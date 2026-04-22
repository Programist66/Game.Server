using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game.Server;
public class GameStateDto
{
    public int[][] Board { get; set; } = null!;
    public string PlayerXName { get; set; } = "";
    public string PlayerOName { get; set; } = "";
    public bool IsXTurn { get; set; }
    public string Status { get; set; } = "";
    public List<string> ChatHistory { get; set; } = new();
}
