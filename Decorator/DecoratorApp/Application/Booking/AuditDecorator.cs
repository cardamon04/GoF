using DecoratorApp.Application.Ports;
using DecoratorApp.Domain;
using DecoratorApp.Shared;

namespace DecoratorApp.Application.Booking;

public sealed class AuditDecorator : CreateBookingUseCaseDecorator
{
    private readonly IAuditLogger _logger;

    public AuditDecorator(ICreateBookingUseCase inner, IAuditLogger logger) : base(inner)
    {
        _logger = logger;
    }

    public override Result<BookingId> Execute(CreateBookingCommand command)
    {
        // 前後に監査ログを差し込む。
        _logger.Info(
            $"CreateBooking start requester={command.RequestedBy} studioId={command.StudioId} date={command.UsageDate} slot={command.TimeSlot}"
        );

        var result = Next(command);

        if (result.IsSuccess && result.Value is not null)
        {
            _logger.Info($"CreateBooking success bookingId={result.Value.Value}");
        }
        else if (result.Error is not null)
        {
            _logger.Warn($"CreateBooking failed reason={result.Error.Message}");
        }

        return result;
    }
}
