using DecoratorApp.Domain;
using DecoratorApp.Shared;

namespace DecoratorApp.Application.Booking;

public abstract class CreateBookingUseCaseDecorator : ICreateBookingUseCase
{
    // 内側のユースケース本体。Decoratorは前後に処理を追加する。
    private readonly ICreateBookingUseCase _inner;

    protected CreateBookingUseCaseDecorator(ICreateBookingUseCase inner)
    {
        _inner = inner;
    }

    protected Result<BookingId> Next(CreateBookingCommand command)
    {
        // 包んでいる本体へ処理を渡す。
        return _inner.Execute(command);
    }

    public abstract Result<BookingId> Execute(CreateBookingCommand command);
}
