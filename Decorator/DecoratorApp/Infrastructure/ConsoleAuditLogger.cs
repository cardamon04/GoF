using System;
using DecoratorApp.Application.Ports;

namespace DecoratorApp.Infrastructure;

public sealed class ConsoleAuditLogger : IAuditLogger
{
    public void Info(string message)
    {
        Console.WriteLine($"[INFO] {message}");
    }

    public void Warn(string message)
    {
        Console.WriteLine($"[WARN] {message}");
    }
}
