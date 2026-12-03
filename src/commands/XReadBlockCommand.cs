using System.Text;
using System.Diagnostics;
using codecrafters_redis.src.commands;
using codecrafters_redis.src.memory;

public class XReadBlockCommand(StreamsManager streamsManager, StreamIdParser streamIdParser) : ICommand
{
    private readonly StreamsManager streamsManager = streamsManager;

    private readonly StreamIdParser streamIdParser = streamIdParser;

    public RespValue Execute(params string[] args)
    {
        if (args.Length < 4 || !args[1].Equals("STREAMS", StringComparison.OrdinalIgnoreCase))
        {
            return new RespError("ERR syntax error");
        }

        if (!long.TryParse(args[0], out var timeoutMilliseconds) || timeoutMilliseconds < 0)
        {
            return new RespError("ERR timeout is not an integer or out of range");
        }

        var streamArgsCount = args.Length - 2;
        if (streamArgsCount % 2 != 0)
        {
            return new RespError("ERR Unbalanced XREAD list of streams: for each stream key an ID or '$' must be specified.");
        }

        var streamCount = streamArgsCount / 2;
        var keys = args.Skip(2).Take(streamCount).ToArray();
        var cursors = new StreamId[streamCount];

        try
        {
            for (int i = 0; i < streamCount; i++)
            {
                var rawId = args[i + 2 + streamCount];
                cursors[i] = rawId == "$"
                    ? streamsManager.GetLastId(keys[i]) ?? new StreamId(0, 0)
                    : streamIdParser.Parse(rawId);

                if (!cursors[i].SequenceNumber.HasValue)
                {
                    return new RespError("ERR Invalid stream ID specified as stream command argument");
                }
            }
        }
        catch (ArgumentException)
        {
            return new RespError("ERR Invalid stream ID specified as stream command argument");
        }

        var stopwatch = Stopwatch.StartNew();
        while (true)
        {
            var observedVersion = streamsManager.GetVersion();
            var response = ReadAvailableEntries(keys, cursors);
            if (response is not null)
            {
                return response;
            }

            if (timeoutMilliseconds > 0)
            {
                var remainingMilliseconds = timeoutMilliseconds - stopwatch.ElapsedMilliseconds;
                if (remainingMilliseconds <= 0)
                {
                    return new RespArray(null);
                }

                var waitMilliseconds = (int)Math.Min(remainingMilliseconds, int.MaxValue);
                if (!streamsManager.WaitForChange(observedVersion, waitMilliseconds))
                {
                    return new RespArray(null);
                }
            }
            else
            {
                streamsManager.WaitForChange(observedVersion, 0);
            }
        }
    }

    private RespArray? ReadAvailableEntries(string[] keys, StreamId[] cursors)
    {
        var results = new List<RespValue>();
        for (int i = 0; i < keys.Length; i++)
        {
            var entries = streamsManager.GetEntriesAfter(keys[i], cursors[i]);
            if (entries.Count == 0)
            {
                continue;
            }

            var serializedEntries = entries.Select(entry => (RespValue)new RespArray([
                new RespBulkString(Encoding.UTF8.GetBytes(entry.Id.ToString())),
                new RespArray([.. entry.Fields.SelectMany(field => new RespValue[]
                {
                    new RespBulkString(Encoding.UTF8.GetBytes(field.Key)),
                    new RespBulkString(Encoding.UTF8.GetBytes(field.Value))
                })])
            ])).ToList();

            results.Add(new RespArray([
                new RespBulkString(Encoding.UTF8.GetBytes(keys[i])),
                new RespArray(serializedEntries)
            ]));
        }

        return results.Count == 0 ? null : new RespArray(results);
    }
}
