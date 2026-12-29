using codecrafters_redis.src;
using codecrafters_redis.src.commands;
using codecrafters_redis.src.memory;

public class CommandsSessionManager : ICommandsSessionManager
{   
    public ICommandsSession CurrentSession { get; private set; }

    public CommandsSessionManager(Memory memory, StreamsManager streamsManager, StreamIdParser streamIdParser)
    {
        Memory = memory;
        StreamsManager = streamsManager;
        StreamIdParser = streamIdParser;

        CurrentSession = new NormalCommandsSession(
            new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase)
            {
                ["PING"] = new PingCommand(),
                ["ECHO"] = new EchoCommand(),
                ["GET"] = new GetCommand(memory),
                ["SET"] = new SetCommand(memory),
                ["TYPE"] = new TypeCommand(memory, streamsManager),
                ["XADD"] = new XAddCommand(streamsManager, streamIdParser),
                ["XRANGE"] = new XRangeCommand(streamsManager, streamIdParser),
                ["XREAD"] = new XReadCommand(
                    new XReadStreamCommand(streamsManager, streamIdParser),
                    new XReadBlockCommand(streamsManager, streamIdParser)
                ),
                ["INCR"] = new IncrCommand(memory),
                ["MULTI"] = new MultiCommand(),
                ["EXEC"] = new ExecCommand(),
            }
        );
    }

    public Memory Memory { get; }
    public StreamsManager StreamsManager { get; }
    public StreamIdParser StreamIdParser { get; }

}



