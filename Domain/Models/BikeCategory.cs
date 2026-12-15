using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class BikeCategory
    {
        public int Id { get; set; }
        public enum CategoryType
        {
            MTB,
            Road,
            Gravel
        }
        public decimal PricePreDay { get; set; }
    }
}
