using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineSYS.Services
{
    public class BookingFacade
    {
        private readonly IBookingPreparationService bookingPreparationService;

        public BookingFacade()
        {
            bookingPreparationService = new BookingPreparationService();
        }

        // This constructor allows for the dependency injection of a custom
        // IBookingPreparationService implementation
        public BookingFacade(IBookingPreparationService bookingPreparationService)
        {
            if (bookingPreparationService == null)
            {
                throw new ArgumentNullException(nameof(bookingPreparationService));
            }

            this.bookingPreparationService = bookingPreparationService;
        }

        public int GetRouteID(string deptAirport, string arrAirport)
        {
            return bookingPreparationService.GetRouteID(deptAirport, arrAirport);
        }

        public decimal GetRoutePrice(string deptAirport, string arrAirport)
        {
            return bookingPreparationService.GetRoutePrice(deptAirport, arrAirport);
        }

        public BookingPreparation PrepareBooking(string deptAirport, string arrAirport, string flightNumber, int routeID)
        {
            BookingPreparation bookingPreparation = new BookingPreparation();
            bookingPreparation.PassengerID = bookingPreparationService.GetNextPassengerID();
            bookingPreparation.RoutePrice = bookingPreparationService.GetRoutePrice(deptAirport, arrAirport);
            bookingPreparation.BookingID = bookingPreparationService.GetNextBookingID();
            bookingPreparation.SeatNumber = bookingPreparationService.GetNextSeatNumber(flightNumber, routeID);

            return bookingPreparation;
        }
    }
}
