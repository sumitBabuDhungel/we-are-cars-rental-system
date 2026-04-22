using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace WeAreCarsRentalSystem
{
    public class Car
    {
        public string CarId { get; set; }
        public string CarType { get; set; }
        public int Mileage { get; set; }
        
        public bool HasBreakdown { get; set; }
        public string FuelType { get; set; }

    }
}
