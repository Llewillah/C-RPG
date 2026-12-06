using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Engine.Models
{
    public class World
    {
        private List<Location> _locations = new List<Location>();

        internal void AddLocation(int xPos, int yPos, string name, string description, string imageName)
        {
            _locations.Add(new Location(xPos, yPos, name, name, $"/Engine;component/Images/Locations/{imageName}"));
        }

        public Location LocationAt(int xPos, int yPos)
        {
            foreach (Location loc in _locations)
            {
                if (loc.xPos == xPos && loc.yPos == yPos)
                {
                    return loc;
                }
            }
            return null;
        }
    }
}