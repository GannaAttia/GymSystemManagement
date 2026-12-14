using System.ComponentModel.DataAnnotations;

namespace GymSystemManagement.ViewModels.Member
{
    public class UpdateMemberViewModel
    {
        public string? Name { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required.")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be 11 digits and start with 010, 011, 012 or 015.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Building Number is required.")]
        [Range(1, 9000, ErrorMessage = "Building Number must be between 1 and 9000.")]
        [Display(Name = "Building Number")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers and spaces.")]
        public string Street { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "City must be between 2 and 150 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces.")]
        public string City { get; set; }
    }
}