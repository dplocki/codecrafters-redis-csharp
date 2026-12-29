namespace codecrafters_redis.src.commandsSessions;

public interface ICommandsSessionManager
{
    ICommandsSession CurrentSession { get; }

    bool IsTransactionCommandSession { get; }

    void BeginTransactionalCommandSession();

    void EndTransactionalCommandSession();
}
