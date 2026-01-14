using DecoratorApp.Domain;
using DecoratorApp.Shared;

namespace DecoratorApp.Application.Booking;

public interface IBookingRepository
{
    Result<BookingId> SaveNew(CreateBookingCommand command);
}
