using DecoratorApp.Domain;
using DecoratorApp.Shared;

namespace DecoratorApp.Application.Booking;

public sealed class ValidationDecorator : CreateBookingUseCaseDecorator
{
    public ValidationDecorator(ICreateBookingUseCase inner) : base(inner)
    {
    }

    public override Result<BookingId> Execute(CreateBookingCommand command)
    {
        // 内側に渡す前に入力を検証する。
        if (string.IsNullOrWhiteSpace(command.StudioId))
        {
            return Result<BookingId>.Fail(new ValidationError("StudioId is required."));
        }

        if (string.IsNullOrWhiteSpace(command.TimeSlot))
        {
            return Result<BookingId>.Fail(new ValidationError("TimeSlot is required."));
        }

        if (string.IsNullOrWhiteSpace(command.RequestedBy))
        {
            return Result<BookingId>.Fail(new ValidationError("RequestedBy is required."));
        }

        return Next(command);
    }
}
