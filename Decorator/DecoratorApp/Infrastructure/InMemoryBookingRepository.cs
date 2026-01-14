using System;
using DecoratorApp.Application.Booking;
using DecoratorApp.Domain;
using DecoratorApp.Shared;

namespace DecoratorApp.Infrastructure;

public sealed class InMemoryBookingRepository : IBookingRepository
{
    public Result<BookingId> SaveNew(CreateBookingCommand command)
    {
        var id = new BookingId(Guid.NewGuid());
        return Result<BookingId>.Ok(id);
    }
}
