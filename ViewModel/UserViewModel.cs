using System.ComponentModel.DataAnnotations;

namespace CMSproject1.ViewModel
{
    public class UserViewModel
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString(); // Auto-generate

        //public string? Phone { get; set; } = "0000000000"; // Default phone
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } // Identity Email

        public string Role { get; set; } // User Role

        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } // Only for creating new users

    }
}
