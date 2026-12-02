using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class Player
    {
        public string name { get; set; }
        public string charClass { get; set; }
        public int health { get; set; }
        public int experience { get; set; }
        public int level { get; set; }
        public int gold { get; set; }
    }
}
