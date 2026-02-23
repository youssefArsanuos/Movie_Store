using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MovieStoreDataLayer
{
    public class DealWithMovies
    {
        public static DataTable getAllMovies()
        {
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"SELECT  
                             ROW_NUMBER() OVER (ORDER BY NoOfRented DESC) AS Most_Ranted,
                             * 
                             FROM Movies
                             where NoOfCopies>0
                             ORDER BY NoOfRented DESC;";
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

        public static bool AddMovie(String MName, int NoOfCopies, String MType,int PricePerDay)
        {
            bool done = false;
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"INSERT INTO Movies (Id ,MName, NoOfCopies, MType, PricePerDay)
                             VALUES (NEWID(),@MName, @NoOfCopies, @MType, @PricePerDay)";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@MName", MName);
            command.Parameters.AddWithValue("@NoOfCopies", NoOfCopies);
            command.Parameters.AddWithValue("@MType", MType);
            command.Parameters.AddWithValue("@PricePerDay", PricePerDay);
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

        public static bool EditMovie(String Id ,String MName, int NoOfCopies, String MType, int PricePerDay)
        {
            bool done = false;
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"Update Movies
                             SET MName =@MName,
                             NoOfCopies =@NoOfCopies,
                             MType =@MType,
                             PricePerDay =@PricePerDay
                             Where Id=@Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", Id);
            command.Parameters.AddWithValue("@MName", MName);
            command.Parameters.AddWithValue("@NoOfCopies", NoOfCopies);
            command.Parameters.AddWithValue("@MType", MType);
            command.Parameters.AddWithValue("@PricePerDay", PricePerDay);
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
        public static bool DeleteMovie(String Id)
        {
            bool done = false;
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"Delete From Movies Where Id=@Id";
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

        public static bool AddRent(String CId, String MId, int NoOfDays)
        {
            bool done = false;
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"Insert Into Rent (CId,MId,NoDays,IsBack,RentDay,BackDay)
                             VALUES (@CId,@MId, @NoOfDays, 0, GETDATE(),DATEADD(DAY, @NoOfDays, GETDATE()))";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CId", CId);
            command.Parameters.AddWithValue("@MId", MId);
            command.Parameters.AddWithValue("@NoOfDays", NoOfDays);
           
            try
            {
                connection.Open();
                int rowAffected = command.ExecuteNonQuery();
                
                if (rowAffected > 0) { done = true; DecreaseCopies(MId); }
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
               
        public static void DecreaseCopies(String Id)
        {
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"Update Movies
                             SET NoOfCopies=NoOfCopies-1,
                             RntedCopies=RntedCopies+1,
                             NoOfRented=NoOfRented+1
                             Where Id=@Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", Id);
            try
            {
                connection.Open();
                int rowAffected = command.ExecuteNonQuery();
                
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
        }

        public static void InreaseCopies(String Id)
        {
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"Update Movies
                             SET NoOfCopies=NoOfCopies+1,
                             RntedCopies=RntedCopies-1
                             Where Id=@Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", Id);
            try
            {
                connection.Open();
                int rowAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }
        }
        public static string ReturnMId(int RId)
        {
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"Select MId from Rent 
                     where Id=@ID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", RId);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null)
                {
                    return result.ToString();
                }
            }
            catch (Exception ex)
            {
                // طباعة الخطأ مهم
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return null;   // ← هنا التغيير المهم
        }


        public static bool BackMovie(int Id)
        {
            bool done = false;
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"Update Rent
                             SET IsBack=1
                             Where Id=@Id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", Id);

            try
            {
                connection.Open();
                int rowAffected = command.ExecuteNonQuery();
                if (rowAffected > 0) { done = true;
                    InreaseCopies(ReturnMId(Id));
                }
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

        public static DataTable getRentingHistory()
        {
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"SELECT
                             Rent.Id as [Rent Id],
                             [Customer Name] = Customers.FName+Customers.LName,
                             Rent.CId as [Customer Id],
                             Customers.Phone,
                             [Movie Name]=Movies.MName,
                             [Movie Id]=Movies.Id,
                             Rent.NoDays,
                             Rent.IsBack,
                             Rent.RentDay,
                             Rent.BackDay
                             from Movies 
                             Join Rent ON MId=Movies.Id
                             Join Customers ON CId=Customers.Id;";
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

        public static int ChecklateFee(String Id)
        {
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"SELECT DATEDIFF(DAY, Rent.BackDay, GETDATE()) AS DaysDiff
                     FROM Rent
                     WHERE Rent.ID = @ID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", Id);   

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return (int)result;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
            finally
            {
                connection.Close();
            }
            return 0;
        }
        public static int CheckAvailable(String Id)
        {
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"select 1 from movies
                            where movies.id=@ID and NoOfCopies>0";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", Id);   

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return (int)result;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
            finally
            {
                connection.Close();
            }
            return 0;
        }

        public static int ReturnCost(String Id,int NoOfDays)
        {
            SqlConnection connection = new SqlConnection(settings.connectionString);
            string query = @"select @NoOfDays*PricePerDay 
                             from movies
                             where Id=@ID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", Id);
            command.Parameters.AddWithValue("@NoOfDays", NoOfDays);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return (int)result;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
            finally
            {
                connection.Close();
            }
            return 0;
        }

    }
}
