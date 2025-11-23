using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.Model
{
    public class Room
    {
        public string Number { get; set; }
        public Dictionary<string, Player> PlayerState { get; set; } = new();
    }
}
