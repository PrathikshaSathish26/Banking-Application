using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HMBank.Entity;
using HMBank.Util;
using Microsoft.Data.SqlClient;

namespace HMBank.DAO
{
    public class BankServiceProviderImpl : CustomerServiceProviderImpl, IBankServiceProvider
    {
        public void CreateAccount(Customer customer, string accountType, float initialBalance)
        {
            using var conn = DBConnUtil.GetConnection();

            // Insert customer
            string customerQuery = @"INSERT INTO Customers (first_name, last_name, DOB, email, phone_number, address)
                                     VALUES (@fname, @lname, @dob, @mail, @phone, @addr);
                                     SELECT SCOPE_IDENTITY();";
            using var customerCmd = new SqlCommand(customerQuery, conn);
            customerCmd.Parameters.AddWithValue("@fname", customer.FirstName);
            customerCmd.Parameters.AddWithValue("@lname", customer.LastName);
            customerCmd.Parameters.AddWithValue("@dob", customer.DOB);
            customerCmd.Parameters.AddWithValue("@mail", customer.Email);
            customerCmd.Parameters.AddWithValue("@phone", customer.PhoneNumber);
            customerCmd.Parameters.AddWithValue("@addr", customer.Address);

            int customerId = Convert.ToInt32(customerCmd.ExecuteScalar());

            // Insert account
            string accountQuery = @"INSERT INTO Accounts (customer_id, account_type, balance)
                                    VALUES (@cid, @type, @balance)";
            using var accCmd = new SqlCommand(accountQuery, conn);
            accCmd.Parameters.AddWithValue("@cid", customerId);
            accCmd.Parameters.AddWithValue("@type", accountType);
            accCmd.Parameters.AddWithValue("@balance", initialBalance);
            accCmd.ExecuteNonQuery();
        }

        public List<Account> ListAccounts()
        {
            var accounts = new List<Account>();
            using var conn = DBConnUtil.GetConnection();
            string query = "SELECT * FROM Accounts";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                accounts.Add(new Account
                {
                    AccountNumber = reader.GetInt32(0),
                    CustomerId = reader.GetInt32(1),
                    AccountType = reader.GetString(2),
                    Balance = (float)reader.GetDouble(3)
                });
            }

            return accounts;
        }

        public void CalculateInterest()
        {
            using var conn = DBConnUtil.GetConnection();
            string query = "UPDATE Accounts SET balance = balance + (balance * 0.045) WHERE account_type = 'savings'";

            using var cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
        }
    }
}
