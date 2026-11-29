namespace codecrafters_redis.src.memory;
public class Stream
{
    private readonly IDictionary<(long timePart, long sequencePart), IDictionary<string, string>> entries = new OrderedDictionary<(long, long), IDictionary<string, string>>();

    private long lastMillisecondsTime = 0;
    private long lastSequenceNumber = 0;

    public long LastMillisecondsTime => lastMillisecondsTime;
    public long LastSequenceNumber => lastSequenceNumber;

    public StreamId Add(StreamId streamId, IDictionary<string, string> fields)
    {
        var newMillisecondsTime = streamId.MillisecondsTime;
        long newSequenceNumber = streamId.SequenceNumber ?? (
            (newMillisecondsTime == lastMillisecondsTime)
            ? lastSequenceNumber + 1
            : newMillisecondsTime == 0 ? 1 : 0
        );

        if (newMillisecondsTime == 0 && newSequenceNumber == 0)
        {
            throw new ArgumentException("The ID specified in XADD must be greater than 0-0");
        }

        if (newMillisecondsTime < lastMillisecondsTime || (newMillisecondsTime == lastMillisecondsTime && newSequenceNumber <= lastSequenceNumber))
        {
            throw new ArgumentException("The ID specified in XADD is equal or smaller than the target stream top item");
        }

        lastMillisecondsTime = newMillisecondsTime;
        lastSequenceNumber = newSequenceNumber;

        entries[(newMillisecondsTime, newSequenceNumber)] = fields;

        return new StreamId(newMillisecondsTime, newSequenceNumber);
    }

    public IEnumerable<(StreamId, IDictionary<string, string>)> RangeTime(StreamId start, StreamId end)
    {
        foreach (var ((timestamp, sequenceNumber), field) in entries)
        {
            if (timestamp < start.MillisecondsTime)
            {
                continue;
            }

            if (start.SequenceNumber.HasValue &&
                timestamp == start.MillisecondsTime &&
                sequenceNumber < start.SequenceNumber.Value)
            {
                continue;
            }

            if (timestamp > end.MillisecondsTime)
            {
                break;
            }

            if (end.SequenceNumber.HasValue &&
                timestamp == end.MillisecondsTime &&
                sequenceNumber > end.SequenceNumber.Value)
            {
                break;
            }

            yield return (new StreamId(timestamp, sequenceNumber), field);
        }
    }
}
