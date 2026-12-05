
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

        string key = args[0]!;

        memory.Set(
            key,
            (int.Parse(memory.GetValue(key)!) + 1).ToString(),
            StoredValueTypes.String,
            TimeSpan.FromMilliseconds(100)
        );

        return new RespSimpleString("OK");
    }
}