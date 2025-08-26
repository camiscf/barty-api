namespace BartyApi.Models
{
    public class Drink
    {
        public int _id { get; set; }
        public string Name { get; set; } = string.Empty;

        public Ingredient Distilled { get; set; }

        public Ingredient Juice { get; set; }
        public Ingredient Syrup { get; set; }
        public Ingredient Mixer { get; set; }
    }
}