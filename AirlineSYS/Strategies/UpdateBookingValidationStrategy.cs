using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineSYS.Strategies
{
    public class UpdateBookingValidationStrategy : IBookingValidationStrategy
    {
        //Validates an existing booking
        public bool Validate(BookingValidationData bookingValidationData)
        {
            if (!ValidateUpdatedBookingPersonalDetails.ValidatePersonalDetails(bookingValidationData.Forename, 
                bookingValidationData.Surname, bookingValidationData.DateOfBirth, bookingValidationData.Email, 
                bookingValidationData.Phone, bookingValidationData.Eircode))
            {
                return false;
            }

            return ValidateUpdatedBookingPersonalDetails.ValidateNumBaggage(bookingValidationData.NumBaggage);
        }
    }
}