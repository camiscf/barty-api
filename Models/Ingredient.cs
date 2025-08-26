namespace BartyApi.Models
{
    public class Ingredient
    {
        public int _id { get; set; }
        public string Name { get; set; } = string.Empty;

        public float Stock { get; set; }

        public float Quantity { get; set; }

    }
}