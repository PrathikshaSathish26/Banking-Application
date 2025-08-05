using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HMBank.Entity;
using HMBank.Util;
using HMBank.Exception;
using Microsoft.Data.SqlClient;

namespace HMBank.DAO
{
    public class CustomerServiceProviderImpl : ICustomerServiceProvider
    {
        public float GetAccountBalance(long accountNumber)
        {
            using var conn = DBConnUtil.GetConnection();
            string query = "SELECT balance FROM Accounts WHERE account_id = @accountId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@accountId", accountNumber);

            var result = cmd.ExecuteScalar();
            if (result == null)
                throw new InvalidAccountException("Account not found.");

            return Convert.ToSingle(result);
        }

        public float Deposit(long accountNumber, float amount)
        {
            float balance = GetAccountBalance(accountNumber) + amount;

            using var conn = DBConnUtil.GetConnection();
            string query = "UPDATE Accounts SET balance = @balance WHERE account_id = @accountId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@balance", balance);
            cmd.Parameters.AddWithValue("@accountId", accountNumber);
            cmd.ExecuteNonQuery();

            return balance;
        }

        public float Withdraw(long accountNumber, float amount)
        {
            float balance = GetAccountBalance(accountNumber);
            if (balance < amount)
                throw new InsufficientFundsException("Insufficient balance.");

            balance -= amount;

            using var conn = DBConnUtil.GetConnection();
            string query = "UPDATE Accounts SET balance = @balance WHERE account_id = @accountId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@balance", balance);
            cmd.Parameters.AddWithValue("@accountId", accountNumber);
            cmd.ExecuteNonQuery();

            return balance;
        }

        public void Transfer(long fromAccountNumber, long toAccountNumber, float amount)
        {
            float fromBalance = Withdraw(fromAccountNumber, amount);
            float toBalance = Deposit(toAccountNumber, amount);
        }

        public Account GetAccountDetails(long accountNumber)
        {
            using var conn = DBConnUtil.GetConnection();
            string query = "SELECT * FROM Accounts WHERE account_id = @accountId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@accountId", accountNumber);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Account
                {
                    AccountNumber = reader.GetInt32(0),
                    CustomerId = reader.GetInt32(1),
                    AccountType = reader.GetString(2),
                    Balance = (float)reader.GetDouble(3)
                };
            }

            throw new InvalidAccountException("Account not found.");
        }
    }
}
