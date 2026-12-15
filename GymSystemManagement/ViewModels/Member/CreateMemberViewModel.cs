using GymSystemManagement.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymSystemManagement.ViewModels.Member
{
    public class CreateMemberViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50,MinimumLength =2,ErrorMessage ="Name Must Be Between 2 and 50 chars")]
        [RegularExpression(@"^[a-zA-Z\s]+$",ErrorMessage = "Name Can only contain Letters and spaces")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100 ,ErrorMessage ="Email Cannot exceed 100 chars")]
        [EmailAddress(ErrorMessage ="Invalid Email Address")]
        [DataType(DataType.EmailAddress)]
        public string  Email{ get; set; }
        [Required(ErrorMessage = "Phone is required.")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be 11 digits.")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Date of Birth is required.")]
        [DataType(DataType.Date)]
        [Display(Name="Date of Birth")]
        public DateOnly DateOfBirth { get; set; }
        [Required(ErrorMessage = "Gender is required.")]
        [EnumDataType(typeof(Gender),ErrorMessage ="Invalid Gender")]
        public Gender  Gender { get; set; }
        [Required(ErrorMessage = "Building Number is required.")]
        [Range(1, 9000, ErrorMessage = "Building Number must be a positive number.")]
        [Display(Name="Building Number")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "City is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "City must be between 2 and 150 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces.")]
        public string City { get; set; }
        [Required(ErrorMessage = "Street is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street can only contain letters and spaces.")]
        public string Street { get; set; }
        [Required(ErrorMessage ="Profile Picture is required")]
        public IFormFile PhotoFile { get; set; }
    }
}
