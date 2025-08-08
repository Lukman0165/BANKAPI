using System.ComponentModel.DataAnnotations;

namespace BankAPI.Models
{
    public class AuthenticateModel
    {
        [Required] // validate the account number is 10 digits using Regexp attribute
        [RegularExpression(@"^[0][1-9]\d{9}$|^[1-9]\d{9}$")]

        public string AccountNumber { get; set; } = null!;
        [Required]
        public string Pin { get; set; } = null!;

    }
}
