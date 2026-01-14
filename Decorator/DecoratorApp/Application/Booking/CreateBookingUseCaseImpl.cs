using DecoratorApp.Domain;
using DecoratorApp.Shared;

namespace DecoratorApp.Application.Booking;

public sealed class CreateBookingUseCaseImpl : ICreateBookingUseCase
{
    private readonly IBookingRepository _repo;

    public CreateBookingUseCaseImpl(IBookingRepository repo)
    {
        _repo = repo;
    }

    public Result<BookingId> Execute(CreateBookingCommand command)
    {
        return _repo.SaveNew(command);
    }
}
