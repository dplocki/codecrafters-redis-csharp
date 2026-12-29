using codecrafters_redis.src.commands;
using codecrafters_redis.src.memory;

namespace codecrafters_redis.src.commandsSessions;

public class CommandsSessionManager : ICommandsSessionManager
{
    public ICommandsSession CurrentSession { get; private set; }
    public Memory Memory { get; }
    public StreamsManager StreamsManager { get; }
    public StreamIdParser StreamIdParser { get; }
    public bool IsTransactionCommandSession => transactionCommandSession == CurrentSession;

    private readonly ICommandsSession normalCommandsSession;
    private readonly ICommandsSession transactionCommandSession;

    public CommandsSessionManager(Memory memory, StreamsManager streamsManager, StreamIdParser streamIdParser)
    {
        Memory = memory;
        StreamsManager = streamsManager;
        StreamIdParser = streamIdParser;

        var commands = BuildCommandsDirectory();
        normalCommandsSession = new NormalCommandsSession(commands);
        transactionCommandSession = new TransactionCommandSession(commands);

        CurrentSession = normalCommandsSession;
    }

    private IDictionary<string, ICommand> BuildCommandsDirectory()
    {
        return new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase)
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
            ["MULTI"] = new MultiCommand(this),
            ["EXEC"] = new ExecCommand(this),
        };
    }

    public void BeginTransactionalCommandSession()
    {
        CurrentSession = transactionCommandSession;
    }

    public void EndTransactionalCommandSession()
    {
        CurrentSession = normalCommandsSession;
    }
}
