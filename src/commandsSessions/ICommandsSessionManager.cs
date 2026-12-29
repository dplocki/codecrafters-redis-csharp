namespace codecrafters_redis.src.commandsSessions;

public interface ICommandsSessionManager
{
    ICommandsSession CurrentSession { get; }
}
