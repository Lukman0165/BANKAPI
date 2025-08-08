using System.ComponentModel.DataAnnotations;

namespace BankAPI.Models
{
    public class GetAccountModel
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string AccountName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public decimal CurrentAccountNumber { get; set; }
        public AccountType AccountType { get; set; } // This would be an enum to show if the account is savings or current
        public string AccountNumberGenerated { get; set; } = null!; // To generate account number
        public DateTime DateCreated { get; set; }
        public DateTime DateLastUpdated
        {
            get; set;
        }
    }
}
