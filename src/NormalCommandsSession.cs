using codecrafters_redis.src;
using codecrafters_redis.src.commands;

public class NormalCommandsSession(IDictionary<string, ICommand> commands) : ICommandsSession
{
    public RespValue Execute(string[] args)
    {
        if (!commands.TryGetValue(args[0], out var command))
        {
            return new RespError("ERR unknown command");
        }

        return command.Execute([.. args.Skip(1)]);
    }
}
