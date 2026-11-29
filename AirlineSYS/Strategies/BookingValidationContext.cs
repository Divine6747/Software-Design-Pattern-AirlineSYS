using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineSYS.Strategies
{
    public class BookingValidationContext
    {
        private IBookingValidationStrategy bookingValidationStrategy;

        //  Constructor of the Dependency Injection
        public BookingValidationContext(IBookingValidationStrategy bookingValidationStrategy)
        {
            if (bookingValidationStrategy == null)
            {
                throw new ArgumentNullException(nameof(bookingValidationStrategy));
            }

            this.bookingValidationStrategy = bookingValidationStrategy;
        }

        // Changies the current validation strategy
        public void SetStrategy(IBookingValidationStrategy bookingValidationStrategy)
        {
            if (bookingValidationStrategy == null)
            {
                throw new ArgumentNullException(nameof(bookingValidationStrategy));
            }

            this.bookingValidationStrategy = bookingValidationStrategy;
        }

        // Executes the selected validation strategy
        public bool Validate(BookingValidationData bookingValidationData)
        {
            if (bookingValidationData == null)
            {
                throw new ArgumentNullException(nameof(bookingValidationData));
            }

            return bookingValidationStrategy.Validate(bookingValidationData);
        }
    }
}