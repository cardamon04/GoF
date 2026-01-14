using System;
using DecoratorApp.Application.Ports;
using DecoratorApp.Shared;

namespace DecoratorApp.Infrastructure;

public sealed class SimpleTransactionManager : ITransactionManager
{
    public Result<T> InTransaction<T>(Func<Result<T>> thunk)
    {
        try
        {
            return thunk();
        }
        catch (Exception ex)
        {
            return Result<T>.Fail(new InfrastructureError($"Transaction failed: {ex.Message}"));
        }
    }
}
