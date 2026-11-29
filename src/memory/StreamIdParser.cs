namespace codecrafters_redis.src.memory;

public class StreamIdParser
{
    public StreamId Parse(string rawId)
    {
        if (rawId == "*")
        {
            return new StreamId(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), null);
        }

        var idTokens = rawId.Split('-');
        if (idTokens.Length != 2 ||
            !long.TryParse(idTokens[0], out var millisecondsTime))
        {
            throw new ArgumentException("Invalid stream ID");
        }

        long? sequenceNumber = null;
        if (idTokens[1] != "*")
        {
            if (!long.TryParse(idTokens[1], out var parsedSequenceNumber))
            {
                throw new ArgumentException("Invalid stream ID");
            }

            sequenceNumber = parsedSequenceNumber;
        }

        return new StreamId(millisecondsTime, sequenceNumber);
    }
}
