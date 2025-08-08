using System.ComponentModel.DataAnnotations;

namespace BankAPI.Models
{
    public class TransactionRequest
    {
        public decimal TransactionAmount { get; set; }
        public string TransactionSourceAccount { get; set; } = null!;
        public string TransactionDestinationAccount { get; set; } = null!;
        public TranType TransactionType { get; set; } // enum
        public DateTime TransactionDate { get; set; } 
    }
}
