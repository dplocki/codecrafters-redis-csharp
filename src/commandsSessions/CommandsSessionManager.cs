using codecrafters_redis.src.commands;
using codecrafters_redis.src.memory;

namespace codecrafters_redis.src.commandsSessions;

public class CommandsSessionManager : ICommandsSessionManager
{
    public ICommandsSession CurrentSession { get; private set; }
    public Memory Memory { get; }
    public StreamsManager StreamsManager { get; }
    public StreamIdParser StreamIdParser { get; }

    public CommandsSessionManager(Memory memory, StreamsManager streamsManager, StreamIdParser streamIdParser)
    {
        Memory = memory;
        StreamsManager = streamsManager;
        StreamIdParser = streamIdParser;

        CurrentSession = BuildNormalCommandsSession();
    }

    private ICommandsSession BuildNormalCommandsSession()
    {
        return new NormalCommandsSession(
            new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase)
            {
                ["PING"] = new PingCommand(),
                ["ECHO"] = new EchoCommand(),
                ["GET"] = new GetCommand(Memory),
                ["SET"] = new SetCommand(Memory),
                ["TYPE"] = new TypeCommand(Memory, StreamsManager),
                ["XADD"] = new XAddCommand(StreamsManager, StreamIdParser),
                ["XRANGE"] = new XRangeCommand(StreamsManager, StreamIdParser),
                ["XREAD"] = new XReadCommand(
                    new XReadStreamCommand(StreamsManager, StreamIdParser),
                    new XReadBlockCommand(StreamsManager, StreamIdParser)
                ),
                ["INCR"] = new IncrCommand(Memory),
                ["MULTI"] = new MultiCommand(),
                ["EXEC"] = new ExecCommand(),
            }
        );
    }
}