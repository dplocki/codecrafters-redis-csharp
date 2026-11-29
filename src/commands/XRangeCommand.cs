using System.Reflection.Metadata.Ecma335;
using System.Text;
using codecrafters_redis.src.commands;
using codecrafters_redis.src.memory;

public class XRangeCommand(StreamsManager streamsManager, StreamIdParser streamIdParser) : ICommand
{
    private readonly StreamsManager streamsManager = streamsManager;

    public RespValue Execute(params string[] args)
    {
        if (args.Length < 3)
        {
            return new RespError("ERR wrong number of arguments for 'XRANGE' command");
        }

        try
        {
            var key = args[0];
            var start = (args[1] == "-")
                ? new StreamId(0, 0)
                : streamIdParser.Parse(args[1]);
               
            var end = ((args[2] == "-") || (args[2] == "+"))
                ? new StreamId(long.MaxValue, long.MaxValue)
                : streamIdParser.Parse(args[2]);

            if (!streamsManager.IsStream(key))
            {
                return new RespError($"ERR there is no stream with key {key}");
            }

            var stream = streamsManager.Get(key);
            var entries = stream
                .RangeTime(start, end)
                .Select(rangeLine =>
                {
                    var (streamId, fields) = rangeLine;

                    return (RespValue)new RespArray([
                        new RespBulkString(Encoding.UTF8.GetBytes(streamId.ToString())),
                        new RespArray([.. fields
                            .SelectMany(kv => new RespValue[]
                            {
                                new RespBulkString(Encoding.UTF8.GetBytes(kv.Key)),
                                new RespBulkString(Encoding.UTF8.GetBytes(kv.Value))
                            })])
                    ]);
                })
                .ToList();

            return new RespArray(entries);
        }
        catch
        {
            return new RespError("ERR incorrect format of arguments for 'XRANGE' command");
        }
    }
}
