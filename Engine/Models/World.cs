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

        internal void AddLocation(Location location)
        {
            _locations.Add(location);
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