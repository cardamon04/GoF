using DecoratorApp.Application.Ports;
using DecoratorApp.Domain;
using DecoratorApp.Shared;

namespace DecoratorApp.Application.Booking;

public sealed class TransactionDecorator : CreateBookingUseCaseDecorator
{
    private readonly ITransactionManager _transactionManager;

    public TransactionDecorator(
        ICreateBookingUseCase inner,
        ITransactionManager transactionManager
    ) : base(inner)
    {
        _transactionManager = transactionManager;
    }

    public override Result<BookingId> Execute(CreateBookingCommand command)
    {
        // 内側の処理をトランザクションで包む。
        return _transactionManager.InTransaction(() => Next(command));
    }
}
