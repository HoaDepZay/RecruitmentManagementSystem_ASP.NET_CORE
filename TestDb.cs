using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connStr = "Data Source=100.109.65.2,1433;Initial Catalog=RecruitmentManagementSystem;User ID=sa;Password=31052006Hoa*;TrustServerCertificate=True";
        try
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                Console.WriteLine("Connected successfully!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Connection failed: " + ex.Message);
        }
    }
}
