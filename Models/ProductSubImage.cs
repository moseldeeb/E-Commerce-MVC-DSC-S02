namespace E_Commerce_DSC_MVC.Models
{
    public class ProductSubImage
    {
        public string Img { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
