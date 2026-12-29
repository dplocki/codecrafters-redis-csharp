using codecrafters_redis.src;

public interface ICommandsSessionManager
{
    ICommandsSession CurrentSession { get; }
}
