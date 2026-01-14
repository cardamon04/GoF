namespace DecoratorApp.Application.Booking;

public sealed record CreateBookingCommand(
    string StudioId,
    DateOnly UsageDate,
    string TimeSlot,
    string RequestedBy
);
