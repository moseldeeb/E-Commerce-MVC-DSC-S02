namespace E_Commerce_DSC_MVC.Models
{
    public class ProductColor
    {
        public int ProductId { get; set; }
        public string Color { get; set; }
        public Product Product { get; set; }

    }
}
