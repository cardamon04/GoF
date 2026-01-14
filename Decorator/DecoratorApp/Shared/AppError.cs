namespace DecoratorApp.Shared;

public abstract record AppError(string Message);

public sealed record ValidationError(string Message) : AppError(Message);

public sealed record AuthorizationError(string Message) : AppError(Message);

public sealed record InfrastructureError(string Message) : AppError(Message);
