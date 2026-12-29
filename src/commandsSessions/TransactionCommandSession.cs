
using codecrafters_redis.src.commands;

namespace codecrafters_redis.src.commandsSessions;

public class TransactionCommandSession(IDictionary<string, ICommand> commands) : ICommandsSession
{
    private readonly List<string[]> queuedCommands = [];

    public RespValue Execute(string[] args)
    {
        var commandName = args[0];
        if (!commands.TryGetValue(commandName, out _))
        {
            return new RespError("ERR unknown command");
        }

        queuedCommands.Add(args);
        return new RespSimpleString("QUEUED");
    }
}
