namespace DecoratorApp.Application.Ports;

public interface IAuditLogger
{
    void Info(string message);
    void Warn(string message);
}
