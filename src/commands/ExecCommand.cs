using codecrafters_redis.src.commands;
using codecrafters_redis.src.commandsSessions;

internal class ExecCommand(ICommandsSessionManager commandsSessionManager) : ICommand
{
    public RespValue Execute(params string[] args)
    {
        if (!commandsSessionManager.IsTransactionCommandSession)
        {
            return new RespError("ERR EXEC without MULTI");
        }

        commandsSessionManager.EndTransactionalCommandSession();
        return new RespArray([]);
    }
}