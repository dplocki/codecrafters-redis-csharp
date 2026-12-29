namespace codecrafters_redis.src;

public interface ICommandsSession
{
    RespValue Execute(string[] args);
}
