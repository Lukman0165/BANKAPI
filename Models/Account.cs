using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BankAPI.Models
{
    [Table("Accounts")]
    public class Account
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string AccountName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public decimal CurrentAccountBalance { get; set; } 
        public AccountType AccountType { get; set; } // This would be an enum to show if the account is savings or current
        public string AccountNumberGenerated { get; set; } = null!; // To generate account number
        // Store the hash and salt for the Transaction pin
        [JsonIgnore]
        public byte[] PinHash { get; set; } = null!; // The [] in byte[] indicates that PinHash is an array of bytes, not a single byte.
        [JsonIgnore]
        public byte[] PinSalt { get; set; } = null!;
        public DateTime DateCreated { get; set; }
        public DateTime DateLastUpdated { get; set; }


        // Generate account number in the constructor
        // First, create a random object

        Random rand = new Random();
        public Account()
        {
            // use 9_000_000_000 so we could get 10 digits
            AccountNumberGenerated = Convert.ToString((long) Math.Floor(rand.NextDouble() * 9_000_000_000L + 1_000_000_000L));

            AccountName = $"{FirstName} {LastName}"; // e.g Lukman Adeoye
        }

    }
    public enum AccountType
    {
        Savings,
        Current,
        Coorporate,
        Government
    }

}