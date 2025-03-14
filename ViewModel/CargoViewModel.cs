using System.ComponentModel.DataAnnotations;

namespace CMSproject1.ViewModel
{
    public class CargoViewModel
    {
        [Key]
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductType { get; set; } = null!;
        public decimal Weight { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Quantity { get; set; }

    }
}
