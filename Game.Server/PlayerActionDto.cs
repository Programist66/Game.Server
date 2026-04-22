using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game.Server;
public class PlayerActionDto
{
    public string? Name { get; set; }
    public int? X { get; set; }
    public int? Y { get; set; }
    public string? Text { get; set; }
}
