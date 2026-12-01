using System.Text;
using codecrafters_redis.src.commands;
using codecrafters_redis.src.memory;

public class XReadCommand(StreamsManager streamsManager, StreamIdParser streamIdParser) : ICommand
{
    private readonly StreamsManager streamsManager = streamsManager;

    private readonly StreamIdParser streamIdParser = streamIdParser;

    public RespValue Execute(params string[] args)
    {
        if (args.Length < 3 || !string.Equals(args[0], "STREAMS", StringComparison.OrdinalIgnoreCase))
        {
            return new RespError("ERR syntax error");
        }

        var streamsAndIds = args.Skip(1).ToArray();
        if (streamsAndIds.Length % 2 != 0)
        {
            return new RespError("ERR Unbalanced XREAD list of streams: for each stream key an ID or '$' must be specified.");
        }

        int streamCount = streamsAndIds.Length / 2;
        var results = new List<RespValue>();

        for (int i = 0; i < streamCount; i++)
        {
            var key = streamsAndIds[i];
            var rawId = streamsAndIds[i + streamCount];

            try
            {
                if (!streamsManager.IsStream(key))
                {
                    continue;
                }

                var stream = streamsManager.Get(key);
                var cursor = streamIdParser.Parse(rawId);

                if (!cursor.SequenceNumber.HasValue)
                {
                    return new RespError("ERR Invalid stream ID specified as stream command argument");
                }

                var entries = Utils.GetEntriesFromStreams(
                    stream,
                    cursor,
                    new StreamId(long.MaxValue, long.MaxValue),
                    exclusiveStart: true);

                if (entries.Values!.Count > 0)
                {
                    results.Add(new RespArray([
                        new RespBulkString(Encoding.UTF8.GetBytes(key)),
                        entries
                    ]));
                }
            }
            catch (ArgumentException)
            {
                return new RespError("ERR Invalid stream ID specified as stream command argument");
            }
        }

        return results.Count == 0 ? new RespArray(null) : new RespArray(results);
    }
}