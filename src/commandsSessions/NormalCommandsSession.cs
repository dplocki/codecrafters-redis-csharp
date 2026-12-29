using codecrafters_redis.src.commands;

namespace codecrafters_redis.src.commandsSessions;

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
