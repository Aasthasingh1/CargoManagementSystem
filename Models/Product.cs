using System;
using System.Collections.Generic;

namespace CMSproject1.Models
{
    public partial class Product
    {
        public Product()
        {
            CargoDetails = new HashSet<CargoDetail>();
        }

        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductType { get; set; } = null!;
        public decimal Weight { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual ICollection<CargoDetail> CargoDetails { get; set; }
    }
}
