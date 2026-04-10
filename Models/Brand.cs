using System.ComponentModel.DataAnnotations;

namespace E_Commerce_DSC_MVC.Models
{
    public class Brand
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [MinLength(3)]
        [MaxLength(20)]
        public string Name { get; set; }
        [MaxLength(250)]
        public string Description { get; set; }
        public bool Status { get; set; }
        public string Img { get; set; } = "defaultImg.png";
        public ICollection<Product>? Products { get; set; }
    }
}
