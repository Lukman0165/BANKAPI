using System.ComponentModel.DataAnnotations;

namespace BankAPI.Models
{
    public class RegisterNewAccountModel
    {
        //public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        // public string AccountName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        // public decimal CurrentAccountNumber { get; set; }
        public AccountType AccountType { get; set; } // This would be an enum to show if the account is savings or current
        //public string AccountNumberGenerated { get; set; } = null!; // To generate account number

        // Store the hash and salt for the Transaction pin
        //public byte[] PinHash { get; set; } = null!; // The [] in byte[] indicates that PinHash is an array of bytes, not a single byte.
        //public byte[] PinSalt { get; set; } = null!;
        public DateTime DateCreated { get; set; }
        public DateTime DateLastUpdated { get; set; }

        // Let's add regular expression
        [Required]
        //[RegularExpression(@"^[0-9](4)$", ErrorMessage ="Pin should not be more than 4 digits")] // it should be a 4 digit string
        public string Pin { get; set; } = null!;
        [Required]

        [Compare("Pin", ErrorMessage = "Pins do not match")]
        public string ConfirmPin { get; set; } = null!;





    }
}
