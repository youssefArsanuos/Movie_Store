using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieStoreDataLayer;
namespace MovieStoreBusinessLayer
{
    public class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int NumOfCopies { get; set; } 
        public string Type { get; set; }
        public int PricePerDay { get; set; }
         public Movie(String Name,int NumOfCopies, String Type,int PricePerDay)
        {
            this.Name = Name;
            this.Type = Type;
            this.PricePerDay = PricePerDay;
            this.NumOfCopies = NumOfCopies;
        }
                

    }
}
