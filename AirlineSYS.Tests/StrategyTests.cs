using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AirlineSYS.Strategies;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AirlineSYS.Tests
{
    [TestClass]
    public class StrategyTests
    {
        // A fke stratey that accepts booking details
        private class ValidBookingStrategy : IBookingValidationStrategy
        {
            public bool Validate(BookingValidationData bookingValidationData)
            {
                return true;
            }
        }

        // A fake strategy that rejects booking details
        private class InvalidBookingStrategy : IBookingValidationStrategy
        {
            public bool Validate(BookingValidationData bookingValidationData)
            {
                return false;
            }
        }

        // A fake strategy that checks the supplied booking data
        private class PassengerNameStrategy : IBookingValidationStrategy
        {
            public bool Validate(BookingValidationData bookingValidationData)
            {
                return bookingValidationData.Forename == "Test";
            }
        }

        //ST-01
        [TestMethod]
        public void Validate_ValidStrategy_ReturnsTrue()
        {
            IBookingValidationStrategy bookingValidationStrategy = new ValidBookingStrategy();
            BookingValidationContext bookingValidationContext = new BookingValidationContext(bookingValidationStrategy);
            BookingValidationData bookingValidationData = new BookingValidationData();

            bool result = bookingValidationContext.Validate(bookingValidationData);

            Assert.IsTrue(result);
        }

        //ST-02
        [TestMethod]
        public void Validate_InvalidStrategy_ReturnsFalse()
        {
            IBookingValidationStrategy bookingValidationStrategy = new InvalidBookingStrategy();
            BookingValidationContext bookingValidationContext = new BookingValidationContext(bookingValidationStrategy);
            BookingValidationData bookingValidationData = new BookingValidationData();

            bool result = bookingValidationContext.Validate(bookingValidationData);

            Assert.IsFalse(result);
        }

        //ST-03
        [TestMethod]
        public void SetStrategy_ChangesValidationBehaviour()
        {
            IBookingValidationStrategy validStrategy = new ValidBookingStrategy();
            IBookingValidationStrategy invalidStrategy = new InvalidBookingStrategy();
            BookingValidationContext bookingValidationContext = new BookingValidationContext(validStrategy);
            BookingValidationData bookingValidationData = new BookingValidationData();

            bool firstResult = bookingValidationContext.Validate(bookingValidationData);

            bookingValidationContext.SetStrategy(invalidStrategy);

            bool secondResult = bookingValidationContext.Validate(bookingValidationData);

            Assert.IsTrue(firstResult);
            Assert.IsFalse(secondResult);
        }

        //ST-04
        [TestMethod]
        public void Validate_PassesBookingDataToStrategy()
        {
            IBookingValidationStrategy bookingValidationStrategy = new PassengerNameStrategy();
            BookingValidationContext bookingValidationContext = new BookingValidationContext(bookingValidationStrategy);
            BookingValidationData bookingValidationData = new BookingValidationData();
            bookingValidationData.Forename = "Test";

            bool firstResult = bookingValidationContext.Validate(bookingValidationData);

            bookingValidationData.Forename = "Invalid";

            bool secondResult = bookingValidationContext.Validate(bookingValidationData);

            Assert.IsTrue(firstResult);
            Assert.IsFalse(secondResult);
        }

        //ST-05
        [TestMethod]
        public void BookingValidationContext_NullStrategy_ThrowsException()
        {
            IBookingValidationStrategy bookingValidationStrategy = null;

            try
            {
                BookingValidationContext bookingValidationContext = new BookingValidationContext(bookingValidationStrategy);
                Assert.Fail("Expected ArgumentNullException was not thrown.");
            }
            catch (ArgumentNullException)
            {
                //Test passed
            }
        }

        //ST-06
        [TestMethod]
        public void SetStrategy_NullStrategy_ThrowsException()
        {
            IBookingValidationStrategy bookingValidationStrategy = new ValidBookingStrategy();
            BookingValidationContext bookingValidationContext = new BookingValidationContext(bookingValidationStrategy);

            try
            {
                bookingValidationContext.SetStrategy(null);
                Assert.Fail("Expected ArgumentNullException was not thrown.");
            }
            catch (ArgumentNullException)
            {
                //Test passed
            }
        }

        //ST-07
        [TestMethod]
        public void Validate_NullBookingData_ThrowsException()
        {
            IBookingValidationStrategy bookingValidationStrategy = new ValidBookingStrategy();
            BookingValidationContext bookingValidationContext = new BookingValidationContext(bookingValidationStrategy);

            try
            {
                bookingValidationContext.Validate(null);
                Assert.Fail("Expected ArgumentNullException was not thrown.");
            }
            catch (ArgumentNullException)
            {
                //Test passed
            }
        }
    }
}