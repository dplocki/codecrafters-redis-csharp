namespace codecrafters_redis.src.memory;

public class StreamsManager
{
    private readonly Dictionary<string, Stream> streams = [];
    private readonly object syncRoot = new();
    private long version;

    public bool IsStream(string key)
    {
        lock (syncRoot)
        {
            return streams.ContainsKey(key);
        }
    }

    public Stream Get(string key)
    {
        lock (syncRoot)
        {
            return streams[key];
        }
    }

    public IEnumerable<KeyValuePair<string, Stream>> GetItems()
    {
        lock (syncRoot)
        {
            return streams.ToList();
        }
    }

    public StreamId? GetLastId(string key)
    {
        lock (syncRoot)
        {
            if (!streams.TryGetValue(key, out var stream))
            {
                return null;
            }

            return new StreamId(stream.LastMillisecondsTime, stream.LastSequenceNumber);
        }
    }

    public IReadOnlyList<(StreamId Id, IDictionary<string, string> Fields)> GetEntriesAfter(string key, StreamId cursor)
    {
        lock (syncRoot)
        {
            if (!streams.TryGetValue(key, out var stream))
            {
                return [];
            }

            return stream
                .RangeTime(cursor, new StreamId(long.MaxValue, long.MaxValue))
                .Where(entry => entry.Item1.MillisecondsTime > cursor.MillisecondsTime ||
                    (entry.Item1.MillisecondsTime == cursor.MillisecondsTime && entry.Item1.SequenceNumber > cursor.SequenceNumber))
                .ToList();
        }
    }

    public long GetVersion()
    {
        lock (syncRoot)
        {
            return version;
        }
    }

    public bool WaitForChange(long observedVersion, int timeoutMilliseconds)
    {
        lock (syncRoot)
        {
            if (version != observedVersion)
            {
                return true;
            }

            if (timeoutMilliseconds == 0)
            {
                Monitor.Wait(syncRoot);
                return true;
            }

            return Monitor.Wait(syncRoot, timeoutMilliseconds);
        }
    }

    public StreamId Add(string key, StreamId streamId, IDictionary<string, string> fields)
    {
        lock (syncRoot)
        {
            if (!streams.ContainsKey(key))
            {
                streams[key] = new Stream();
            }

            var stream = streams[key];
            var addedId = stream.Add(streamId, fields);
            version++;
            Monitor.PulseAll(syncRoot);
            return addedId;
        }
    }
}
