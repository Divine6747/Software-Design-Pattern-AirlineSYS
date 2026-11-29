using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineSYS.Services
{
    public interface IBookingPreparationService
    {
        int GetRouteID(string deptAirport, string arrAirport);
        decimal GetRoutePrice(string deptAirport, string arrAirport);
        int GetNextPassengerID();
        int GetNextBookingID();
        int GetNextSeatNumber(string flightNumber, int routeID);
    }
}
