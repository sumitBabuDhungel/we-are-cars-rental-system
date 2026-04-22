using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeAreCarsRentalSystem
{
        public class Booking { 
            public int NumberOfDays { get; set; }
            public double TotalCost { get; set; }
            public Customer Customer { get; set; }
            public Car Car { get; set; }
        }
    
}
