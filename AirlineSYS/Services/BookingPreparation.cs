using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AirlineSYS.Services
{
    public class BookingPreparation
    {
        public int PassengerID { get; set; }
        public int BookingID { get; set; }
        public decimal RoutePrice { get; set; }
        public int SeatNumber { get; set; }
    }
}
