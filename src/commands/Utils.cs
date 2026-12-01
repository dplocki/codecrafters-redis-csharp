using System.Text;
using codecrafters_redis.src.memory;

internal static class Utils
{
    public static RespArray GetEntriesFromStreams(codecrafters_redis.src.memory.Stream stream, StreamId start, StreamId end, bool exclusiveStart = false)
    {
        var entries = stream
            .RangeTime(start, end)
            .Where(rangeLine => !exclusiveStart || IsAfter(rangeLine.Item1, start))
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

    private static bool IsAfter(StreamId entry, StreamId cursor)
    {
        return entry.MillisecondsTime > cursor.MillisecondsTime ||
            (entry.MillisecondsTime == cursor.MillisecondsTime && entry.SequenceNumber > cursor.SequenceNumber);
    }
}