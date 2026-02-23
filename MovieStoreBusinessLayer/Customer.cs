using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieStoreBusinessLayer
{
    public class Customer
    {
        public int Id { get; set; }
        public string Phone { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }

        public Customer( String FName, String LName, String Phone)
        {
            this.Phone = Phone;
            this.FName = FName;
            this.LName = LName;
        }
    }
}
