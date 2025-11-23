using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.Model
{
    public class RoomAction
    {
        public string Actor { get; set; }
        public string GroupId { get; set; }
        public int ActionType { get; set; }
        public string Target { get; set; }
    }
}
