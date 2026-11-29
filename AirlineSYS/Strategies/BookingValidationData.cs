using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineSYS.Strategies
{
    public class BookingValidationData
    {
        public string Forename { get; set; }
        public string Surname { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Eircode { get; set; }
        public string PaymentAmountText { get; set; }
        public decimal RoutePrice { get; set; }
        public string FlightPriceText { get; set; }
        public int NumBaggage { get; set; }
    }
}