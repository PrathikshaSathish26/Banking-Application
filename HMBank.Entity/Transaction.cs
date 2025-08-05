using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMBank.Entity
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int AccountId { get; set; }
        public string TransactionType { get; set; } = string.Empty;  // deposit, withdrawal, transfer
        public float Amount { get; set; }
        public DateTime TransactionDate { get; set; }

        public override string ToString()
        {
            return $"Transaction ID: {TransactionId}, Type: {TransactionType}, Amount: {Amount}, Date: {TransactionDate}";
        }
    }
}
