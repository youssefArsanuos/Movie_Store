using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieStoreDataLayer
{
    public class DealWithCustomers
    {
        public static DataTable getAllCustomers()
        {
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = "Select * from Customers";
            DataTable dt = new DataTable();
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        public static bool AddCustomer(String FName,String LName,String Phone)
        {
            bool done = false;
            SqlConnection connection=new SqlConnection(settings.connectionString);
            string query = @"INSERT INTO Customers (Id, FName, LName, Phone)
                             VALUES (NEWID(), @FName, @LName, @Phone)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@FName", FName);
            command.Parameters.AddWithValue("@LName", LName);
            command.Parameters.AddWithValue("@Phone", Phone);
            try {
                connection.Open();
                int rowAffected = command.ExecuteNonQuery();
                if (rowAffected > 0) { done = true; }
            }
            catch (Exception ex) { 
            
            }
            finally
            {
                  connection.Close(); 
              }
            return done;
        }

        public static bool EditCustomer(String Id, String FName, String LName, String Phone)
        {
            bool done = false;
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"Update Customers
                             SET FName =@FName,
                             LName =@LName,
                             Phone =@Phone
                             Where Id=@Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", Id);
            command.Parameters.AddWithValue("@FName", FName);
            command.Parameters.AddWithValue("@LName", LName);
            command.Parameters.AddWithValue("@Phone", Phone); 
            try
            {
                connection.Open();
                int rowAffected = command.ExecuteNonQuery();
                if (rowAffected > 0) { done = true; }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return done;
        }
        public static bool DeleteCustomer(String Id)
        {
            bool done = false;
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"Delete From Customers Where Id=@Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", Id);
            
            try
            {
                connection.Open();
                int rowAffected = command.ExecuteNonQuery();
                if (rowAffected > 0) { done = true; }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
            return done;
        }

    }
}
