using System;
using System.Collections.Generic;

namespace CMSproject1.Models
{
    public partial class CargoDetail
    {
        public int BookingId { get; set; }
        public int? ProductId { get; set; }
        public int? CargoId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }

        public virtual Cargo? Cargo { get; set; }
        public virtual Product? Product { get; set; }
    }
}
