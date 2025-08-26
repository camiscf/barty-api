namespace BartyApi.Models
{
    public class Ingredient
    {
        public int _id { get; set; }
        public string Name { get; set; } = string.Empty;

        public Status Status { get; set; }

        public Datetime PlacedAt { get; set; }
        public Datetime ReadyAt { get; set; }
        public string Customer { get; set; }

        public Drink _idDrink { get; set; }
    }
}