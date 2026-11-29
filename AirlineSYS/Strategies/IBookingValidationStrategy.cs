using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirlineSYS.Strategies
{
    public interface IBookingValidationStrategy
    {
        bool Validate(BookingValidationData bookingValidationData);
    }
}