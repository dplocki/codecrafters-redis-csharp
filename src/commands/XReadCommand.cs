using codecrafters_redis.src.commands;

public class XReadCommand(XReadStreamCommand xreadStreamCommand, XReadBlockCommand xreadBlockCommand) : ICommand
{
    public RespValue Execute(params string[] args)
    {
        var command = args[0].ToUpper();
        var remainingArgs = args.Skip(1).ToArray();

        if (command == "STREAMS")
        {
            return xreadStreamCommand.Execute(remainingArgs);
        }
        else if (command == "BLOCK")
        {
            return xreadBlockCommand.Execute(remainingArgs);
        }

        return new RespError("ERR syntax error");
    }
}
