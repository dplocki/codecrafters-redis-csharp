using codecrafters_redis.src.commands;

internal class ExecCommand : ICommand
{
    public RespValue Execute(params string[] args)
    {
        return new RespError("ERR EXEC without MULTI");
    }
}