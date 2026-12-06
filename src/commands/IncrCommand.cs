
using codecrafters_redis.src.commands;
using codecrafters_redis.src.memory;

public class IncrCommand(Memory memory) : ICommand
{
    public RespValue Execute(params string[] args)
    {
        if (args.Length == 0)
        {
            return new RespError("ERR wrong number of arguments for 'INCR' command");
        }

        var key = args[0];
        var storedValue = memory.Get(key);
        long currentValue;
        switch (storedValue)
        {
            case null:
                currentValue = 0;
                break;

            case RespInteger integer:
                currentValue = integer.Value;
                break;

            case RespBulkString { Value: not null } bulkString when long.TryParse(
                    System.Text.Encoding.UTF8.GetString(bulkString.Value),
                    System.Globalization.NumberStyles.AllowLeadingSign,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out long parsedValue):
                currentValue = parsedValue;
                break;

            case RespBulkString:
                return new RespError("ERR value is not an integer or out of range");

            default:
                return new RespError("WRONGTYPE Operation against a key holding the wrong kind of value");
        }

        long newValue;
        try
        {
            newValue = checked(currentValue + 1);
        }
        catch (OverflowException)
        {
            return new RespError("ERR increment or decrement would overflow");
        }

        memory.Set(
            key,
            new RespInteger(newValue),
            StoredValueTypes.String,
            TimeSpan.FromMilliseconds(100)
        );

        return new RespInteger(newValue);
    }
}