using SQLite;
using SQLiteNetExtensions.Attributes;
using System.Collections.Generic;
using TiseRalucaLab7.Models;

namespace TiseRalucaLab7.Models 
{
    public class Product
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string Description { get; set; }

        [OneToMany]
        public List<ListProduct> ListProducts { get; set; }
    }
}