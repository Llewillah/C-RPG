using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class Location
    {
        public int xPos { get; set; }
        public int yPos { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string imageName { get; set; }
        public List<Quest> quests { get; set; } = new List<Quest>();
    }
}
