using DecoratorApp.Domain;
using DecoratorApp.Shared;

namespace DecoratorApp.Application.Booking;

public interface ICreateBookingUseCase
{
    Result<BookingId> Execute(CreateBookingCommand command);
}
