using System;
using System.Collections.Generic;
using System.Text;
using Engine.Models;

namespace Engine.Factories
{
    internal class WorldFactory
    {
        internal World CreateWorld() 
        {
            World world = new World();
            world.AddLocation(0, -1, "Home", "Your Home", "/Engine;component/Images/Locations/Home.png");
            return world;
        }
    }
}
