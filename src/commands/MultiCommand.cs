using codecrafters_redis.src.commands;

public class MultiCommand : ICommand
{
    public RespValue Execute(params string[] args)
    {
        return new RespSimpleString("OK");
    }
}