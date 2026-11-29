using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AirlineSYS.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AirlineSYS.Tests
{
    [TestClass]
    public class FacadeTests
    {
        // A fake subsystem for testing without a db connection
        private class FakeBookingPreparationService : IBookingPreparationService
        {
            public int GetRouteID(string deptAirport, string arrAirport)
            {
                if (deptAirport == "DUB" && arrAirport == "LHR")
                {
                    return 1;
                }

                return -1;
            }

            public decimal GetRoutePrice(string deptAirport, string arrAirport)
            {
                return 150.00m;
            }

            public int GetNextPassengerID()
            {
                return 4;
            }

            public int GetNextBookingID()
            {
                return 4;
            }

            public int GetNextSeatNumber(string flightNumber, int routeID)
            {
                return 4;
            }
        }

        //FA-01
        [TestMethod]
        public void GetRouteID_ExistingRoute_ReturnsRouteID()
        {
            IBookingPreparationService bookingPreparationService = new FakeBookingPreparationService();
            BookingFacade bookingFacade = new BookingFacade(bookingPreparationService);

            int routeID = bookingFacade.GetRouteID("DUB", "LHR");

            Assert.AreEqual(1, routeID);
        }

        //FA-02
        [TestMethod]
        public void GetRouteID_NonExistingRoute_ReturnsMinusOne()
        {
            IBookingPreparationService bookingPreparationService = new FakeBookingPreparationService();
            BookingFacade bookingFacade = new BookingFacade(bookingPreparationService);

            int routeID = bookingFacade.GetRouteID("XXX", "YYY");

            Assert.AreEqual(-1, routeID);
        }

        //FA-03
        [TestMethod]
        public void GetRoutePrice_ReturnsCorrectPrice()
        {
            IBookingPreparationService bookingPreparationService = new FakeBookingPreparationService();
            BookingFacade bookingFacade = new BookingFacade(bookingPreparationService);

            decimal routePrice = bookingFacade.GetRoutePrice("DUB", "LHR");

            Assert.AreEqual(150.00m, routePrice);
        }

        //FA-04
        [TestMethod]
        public void PrepareBooking_ReturnsCorrectBookingDetails()
        {
            IBookingPreparationService bookingPreparationService = new FakeBookingPreparationService();
            BookingFacade bookingFacade = new BookingFacade(bookingPreparationService);

            BookingPreparation bookingPreparation = bookingFacade.PrepareBooking("DUB", "LHR", "TS0001", 1);

            Assert.IsNotNull(bookingPreparation);
            Assert.AreEqual(4, bookingPreparation.PassengerID);
            Assert.AreEqual(4, bookingPreparation.BookingID);
            Assert.AreEqual(150.00m, bookingPreparation.RoutePrice);
            Assert.AreEqual(4, bookingPreparation.SeatNumber);
        }

        //FA-05
        [TestMethod]
        public void BookingFacade_NullService_ThrowsException()
        {
            IBookingPreparationService bookingPreparationService = null;

            try
            {
                BookingFacade bookingFacade = new BookingFacade(bookingPreparationService);
                Assert.Fail("Expected ArgumentNullException was not thrown.");
            }
            catch (ArgumentNullException)
            {
                //Test passes
            }
        }
    }
}
