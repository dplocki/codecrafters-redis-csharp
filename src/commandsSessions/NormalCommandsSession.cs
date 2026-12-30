using codecrafters_redis.src.commands;

namespace codecrafters_redis.src.commandsSessions;

public class NormalCommandsSession(CommandsSessionManager commandsSessionManager, IDictionary<string, ICommand> commands) : ICommandsSession
{
    public RespValue Execute(string[] args)
    {
        var commandName = args[0];

        if (commandName.Equals("DISCARD", StringComparison.OrdinalIgnoreCase))
        {
            return new RespError("ERR DISCARD without MULTI");
        }

        if (commandName.Equals("EXEC", StringComparison.OrdinalIgnoreCase))
        {
            return new RespError("ERR EXEC without MULTI");
        }

        if (commandName.Equals("MULTI", StringComparison.OrdinalIgnoreCase))
        {
            commandsSessionManager.BeginTransactionalCommandSession();
            return new RespSimpleString("OK");
        }

        if (!commands.TryGetValue(commandName, out var command))
        {
            return new RespError("ERR unknown command");
        }

        return command.Execute([.. args.Skip(1)]);
    }
}
