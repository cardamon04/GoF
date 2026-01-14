using DecoratorApp.Application.Ports;

namespace DecoratorApp.Application.Booking;

public sealed class CreateBookingWiring
{
    private readonly IBookingRepository _repo;
    private readonly ITransactionManager _tx;
    private readonly IAuditLogger _logger;

    public CreateBookingWiring(
        IBookingRepository repo,
        ITransactionManager tx,
        IAuditLogger logger
    )
    {
        _repo = repo;
        _tx = tx;
        _logger = logger;
    }

    public ICreateBookingUseCase Build()
    {
        // 内側（本体）から外側（周辺責務）へ順に組み立てる。
        var core = new CreateBookingUseCaseImpl(_repo);
        var validated = new ValidationDecorator(core);
        var authorized = new AuthorizationDecorator(validated, new[] { "TA-" });
        var transactional = new TransactionDecorator(authorized, _tx);
        var audited = new AuditDecorator(transactional, _logger);

        return audited;
    }
}
