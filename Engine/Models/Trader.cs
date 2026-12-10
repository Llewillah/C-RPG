namespace Engine.Models
{
    public class Trader: LivingEntity
    {
        public int id { get; }
        public Trader(int id, string name) : base(name, 9999, 9999)
        {
            this.id = id;
        }
    }
}
