using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineSYS.Strategies
{
    public class CreateBookingValidationStrategy : IBookingValidationStrategy
    {
        //Validates all new bookings
        public bool Validate(BookingValidationData bookingValidationData)
        {
            return ValidateBookingPersonalDetails.ValidateBookingField(bookingValidationData.Forename,
                bookingValidationData.Surname, bookingValidationData.DateOfBirth, bookingValidationData.Email, 
                bookingValidationData.Phone, bookingValidationData.Eircode, bookingValidationData.PaymentAmountText,
                bookingValidationData.RoutePrice, bookingValidationData.FlightPriceText);
        }
    }
}