namespace LeHoangLong.Models
{
    public class ProductImage
    {
        public int Id { get; set; }
        public string url {  get; set; }
        public int ProductId {  get; set; }
        public Product? Product { get; set; }
    }
}
