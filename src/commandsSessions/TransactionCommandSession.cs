
using codecrafters_redis.src.commands;

namespace codecrafters_redis.src.commandsSessions;

public class TransactionCommandSession(CommandsSessionManager commandsSessionManager, IDictionary<string, ICommand> commands) : ICommandsSession
{
    private readonly List<string[]> queuedCommands = [];

    public RespValue Execute(string[] args)
    {
        var commandName = args[0];

        if (commandName.Equals("DISCARD", StringComparison.OrdinalIgnoreCase))
        {
            commandsSessionManager.EndTransactionalCommandSession();
            queuedCommands.Clear();
            return new RespSimpleString("OK");
        }

        if (commandName.Equals("EXEC", StringComparison.OrdinalIgnoreCase))
        {
            var responses = new List<RespValue>(queuedCommands.Count);

            commandsSessionManager.EndTransactionalCommandSession();

            foreach (var queuedArgs in queuedCommands)
            {
                if (commands.TryGetValue(queuedArgs[0], out var queuedCommand))
                {
                    responses.Add(queuedCommand.Execute([.. queuedArgs.Skip(1)]));
                }
                else
                {
                    responses.Add(new RespError("ERR unknown command"));
                }
            }

            return new RespArray(responses);
        }

        if (!commands.TryGetValue(commandName, out _))
        {
            return new RespError("ERR unknown command");
        }

        queuedCommands.Add(args);
        return new RespSimpleString("QUEUED");
    }
}
