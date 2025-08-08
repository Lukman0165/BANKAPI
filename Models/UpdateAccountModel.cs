using System.ComponentModel.DataAnnotations;

namespace BankAPI.Models
{
    public class UpdateAccountModel
    {
        [Key]
        public int Id { get; set; }
        
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;

        [Required]
        [RegularExpression(@"^[0-9](4)$", ErrorMessage = "Pin should not be more than 4 digits")] // it should be a 4 digit string
        public string Pin { get; set; } = null!;
        [Required]
        [Compare("Pin", ErrorMessage = "Pins do not match")] // to compare both of them
        public string ConfirmPin { get; set; } = null!;
        public DateTime DateLastUpdated { get; set; }

    }
}
