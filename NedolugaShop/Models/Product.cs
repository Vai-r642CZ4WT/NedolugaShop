namespace KnafeShop.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Category { get; set; }
        public int Price { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
       
    

        public override string ToString()
        {
            return $"Идентификатор: {Id}";
        }
    }
}
