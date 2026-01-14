using DecoratorApp.Domain;
using DecoratorApp.Shared;

namespace DecoratorApp.Application.Booking;

public sealed class AuthorizationDecorator : CreateBookingUseCaseDecorator
{
    private readonly HashSet<string> _allowedRequesterPrefixes;

    public AuthorizationDecorator(
        ICreateBookingUseCase inner,
        IEnumerable<string> allowedRequesterPrefixes
    ) : base(inner)
    {
        _allowedRequesterPrefixes = new HashSet<string>(allowedRequesterPrefixes);
    }

    public override Result<BookingId> Execute(CreateBookingCommand command)
    {
        // 内側に渡す前に認可チェックを行う。
        var ok = false;
        foreach (var prefix in _allowedRequesterPrefixes)
        {
            if (command.RequestedBy.StartsWith(prefix))
            {
                ok = true;
                break;
            }
        }

        if (!ok)
        {
            return Result<BookingId>.Fail(
                new AuthorizationError("Requester is not allowed to create bookings.")
            );
        }

        return Next(command);
    }
}
