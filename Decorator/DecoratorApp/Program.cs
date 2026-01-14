using DecoratorApp.Application.Booking;
using DecoratorApp.Domain;
using DecoratorApp.Infrastructure;
using DecoratorApp.Shared;

var repo = new InMemoryBookingRepository();
var tx = new SimpleTransactionManager();
var logger = new ConsoleAuditLogger();

var wiring = new CreateBookingWiring(repo, tx, logger);
var useCase = wiring.Build();

var okCommand = new CreateBookingCommand(
    "ST-01",
    DateOnly.FromDateTime(DateTime.Today),
    "AM",
    "TA-001"
);

var okResult = useCase.Execute(okCommand);
PrintResult("OK", okResult);

var ngCommand = new CreateBookingCommand(
    "ST-01",
    DateOnly.FromDateTime(DateTime.Today),
    "PM",
    "USER-99"
);

var ngResult = useCase.Execute(ngCommand);
PrintResult("NG", ngResult);

static void PrintResult(string label, Result<BookingId> result)
{
    if (result.IsSuccess && result.Value is not null)
    {
        Console.WriteLine($"{label}: bookingId={result.Value.Value}");
        return;
    }

    if (result.Error is not null)
    {
        Console.WriteLine($"{label}: error={result.Error.Message}");
    }
}
