using codecrafters_redis.src.commands;
using codecrafters_redis.src.commandsSessions;

public sealed class MultiCommand(CommandsSessionManager commandsSessionManager) : ICommand
{
    public RespValue Execute(params string[] args)
    {
        commandsSessionManager.BeginTransactionalCommandSession();
        return new RespSimpleString("OK");
    }
}
