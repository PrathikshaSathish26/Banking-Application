using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace HMBank.Entity
{
    public class Account
    {
        public int AccountNumber { get; set; }
        public int CustomerId { get; set; }
        public string AccountType { get; set; } = string.Empty;  // savings, current, zero_balance
        public float Balance { get; set; }

        public override string ToString()
        {
            return $"Account ID: {AccountNumber}, Type: {AccountType}, Balance: {Balance}";
        }
    }
}
