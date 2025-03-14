using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMSproject1.Models
{
    public partial class Cargo
    {
        public Cargo()
        {
            CargoDetails = new HashSet<CargoDetail>();
        }
        public string CustomerId { get; set; }
        public int CargoId { get; set; }
        [Required]
        public string? SourceLocation { get; set; }
        [Required]
        public string? DestinationLocation { get; set; }
        
        public string CargoType { get; set; } = null!;
        public string? BookingStatus { get; set; }
        public DateTime? BookingDate { get; set; }
        public DateTime? EstimatedArrival { get; set; }

        public virtual ICollection<CargoDetail> CargoDetails { get; set; }
    }
}
