using System;
using DecoratorApp.Shared;

namespace DecoratorApp.Application.Ports;

public interface ITransactionManager
{
    Result<T> InTransaction<T>(Func<Result<T>> thunk);
}
