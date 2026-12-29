namespace codecrafters_redis.src.commandsSessions;

public interface ICommandsSession
{
    RespValue Execute(string[] args);
}
