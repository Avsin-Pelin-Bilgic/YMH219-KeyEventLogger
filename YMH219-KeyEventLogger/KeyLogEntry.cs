namespace YMH219_KeyEventLogger;

public record KeyLogEntry(DateTime Time, string KeyName, string EventType)
{
    public override string ToString() =>
        $"[{Time:yyyy-MM-dd HH:mm:ss.fff}]  {EventType,-4}  {KeyName}";
}