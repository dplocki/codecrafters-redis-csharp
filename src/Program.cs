using System.Net;
using System.Net.Sockets;
using codecrafters_redis.src.memory;

var server = new TcpListener(IPAddress.Any, 6379);
var clientHandler = new ClientHandler(new StreamIdParser());

server.Start();
while (true)
{
    var client = server.AcceptSocket();
    _ = Task.Run(() => clientHandler.Handle(client));
}
