using HMBank.Entity;
using System.Collections.Generic;

namespace HMBank.DAO
{
    public interface IBankServiceProvider : ICustomerServiceProvider
    {
        void CreateAccount(Customer customer, string accountType, float initialBalance);
        List<Account> ListAccounts();
        void CalculateInterest();
    }
}