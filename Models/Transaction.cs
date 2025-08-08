using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BankAPI.Models
{
    [Table("Transactions")]
    public class Transaction
    {
        [Key]
        public int Id { get; set; }
        public string TransactionUniqueReference { get; set; } = null!; // should be generated in every instance of this class
        public decimal TransactionAmount { get; set; }
        public TranStatus TransactionStatus { get; set; } // enum
        public bool IsSuccessful => TransactionStatus.Equals(TranStatus.Success);
        public string TransactionSourceAccount { get; set; } = null!;
        public string TransactionDestinationAccount { get; set; } = null!;
        public string TransactionParticulars { get; set; } = null!;
        public TranType TransactionType { get; set; } // enum
        public DateTime TransactionDate { get; set; }

        public Transaction()
        {
            // A 27-character unique string based on a GUID, with no hyphens, and starting from the second character.
            TransactionUniqueReference = $"{Guid.NewGuid().ToString().Replace("-", "").Substring(1, 27)}"; // globally unique identifer
        }

    }

    public enum TranStatus
    {
        Failed,
        Success,
        Error
    }

    public enum TranType
    {
        Deposit,
        Withdrawal,
        Transfer,
    }
}