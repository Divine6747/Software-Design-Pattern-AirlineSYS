using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineSYS.Services
{
    public class BookingPreparationService : IBookingPreparationService
    {
        public int GetRouteID(string deptAirport, string arrAirport)
        {
            Route route = new Route();
            return route.getRouteID(deptAirport, arrAirport);
        }

        public decimal GetRoutePrice(string deptAirport, string arrAirport)
        {
            return Passenger.getRoutePrice(deptAirport, arrAirport);
        }

        public int GetNextPassengerID()
        {
            return Passenger.getNextPassengerID();
        }

        public int GetNextBookingID()
        {
            return Booking.getNextBookingID();
        }

        public int GetNextSeatNumber(string flightNumber, int routeID)
        {
            return Booking.getNextSeatNumber(flightNumber, routeID);
        }
    }
}