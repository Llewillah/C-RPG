using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Models
{
    public class ItemPercentage
    {
        public int id { get; }
        public int percentage { get; }

        public ItemPercentage(int id, int percentage)
        {
            this.id = id;
            this.percentage = percentage;
        }
    }
}
