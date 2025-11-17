namespace GenericDelegate.Models
{
    public class Product:BaseEntity
    {
        
        public string Name { get; set; }
        public double Weight {  get; set; }
        public DateTime CreatedDate { get; set; }
        public double Price {  get; set; }
        public string Description { get; set; }
        public string Color {  get; set; }

        
    }
}
