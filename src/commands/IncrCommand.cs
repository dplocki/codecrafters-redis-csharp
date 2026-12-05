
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

        var key = args[0]!;
        var newValue = (int.Parse(memory.GetValue(key)!) + 1).ToString();

        memory.Set(
            key,
            newValue,
            StoredValueTypes.String,
            TimeSpan.FromMilliseconds(100)
        );

        return new RespSimpleString(newValue);
    }
}