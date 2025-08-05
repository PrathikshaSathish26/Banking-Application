using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;

namespace HMBank.Util
{
    public class DBConnUtil
    {
        private static readonly string connectionString =
            @"Server=.\SQLEXPRESS;Database=HMBank;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                return conn;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("❌ Database connection error: " + ex.Message);
                return null;
            }
        }
    }
}


