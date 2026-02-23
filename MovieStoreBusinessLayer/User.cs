using MovieStoreDataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MovieStoreBusinessLayer
{
    public class User
    {
        public static bool AddCutomer(Customer cus)
        {
            return DealWithCustomers.AddCustomer(cus.FName, cus.LName, cus.Phone);
        }
        public static bool RemoveCutomer(String Id)
        {
            return DealWithCustomers.DeleteCustomer(Id);
        }
        public static bool EditCustomer(String Id, String FName, String LName, String Phone)
        {
            return DealWithCustomers.EditCustomer(Id, FName, LName, Phone);
        }
        public static bool RentMovie(String CId, String MId, int NoOfDays)
        {
            return (DealWithMovies.AddRent(CId, MId, NoOfDays)); 

        }
        public static DataTable RentingHistory()
        {
            return DealWithMovies.getRentingHistory();
        }
        public static DataTable GetAllMovies()
        {
            return DealWithMovies.getAllMovies();
        }
        public static DataTable GetAllCustomers()
        {
            return DealWithCustomers.getAllCustomers();
        }
        public static bool AddMovie(Movie movie)
        {
            return DealWithMovies.AddMovie(movie.Name, movie.NumOfCopies, movie.Type, movie.PricePerDay);
        }
        public static bool RemoveMovie(String Id)
        {
            return DealWithMovies.DeleteMovie(Id);
        }
        public static bool EditMovie(String Id, String MName, int NoOfCopies, String MType, int PricePerDay)
        {
            return DealWithMovies.EditMovie(Id, MName, NoOfCopies,MType, PricePerDay);
        }
        public static bool BackMovie(string Idd)
        {
            int Id =int.Parse(Idd);
            return DealWithMovies.BackMovie(Id);
         
        }
        public static int ChecklateFee(String Id)
        {
            return DealWithMovies.ChecklateFee(Id);
        }
        public static int ReturnCost(String Id,  int NoofDays)
        {
            return DealWithMovies.ReturnCost(Id,  NoofDays);

        }
    }
}
