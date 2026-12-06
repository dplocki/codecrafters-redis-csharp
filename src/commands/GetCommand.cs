using codecrafters_redis.src.memory;

namespace codecrafters_redis.src.commands;

public sealed class GetCommand(Memory memory) : ICommand
{
    public RespValue Execute(params string[] args)
    {
        if (args.Length != 1)
        {
            return new RespError("ERR wrong number of arguments for 'get' command");
        }

        var value = memory.Get(args[0]);
        return value switch
        {
            null => new RespBulkString(null),
            RespBulkString bulkString => bulkString,
            RespInteger integer => new RespBulkString(System.Text.Encoding.UTF8.GetBytes(integer.Value.ToString(System.Globalization.CultureInfo.InvariantCulture))),
            RespSimpleString simpleString => new RespBulkString(System.Text.Encoding.UTF8.GetBytes(simpleString.Value)),
            _ => new RespError("ERR Operation against a key holding the wrong kind of value")
        };
    }
}
