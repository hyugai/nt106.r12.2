using System.Net.Sockets;
using System.Text;

namespace lab03.forms;

public class ClientSession
{
    public TcpClient Client { get; }
    public StreamWriter Writer { get; }

    // ensure more than 1 broadcast not writing to the same stream simutaneously
    public SemaphoreSlim WriteLock { get; } = new(1, 1);

    public ClientSession(TcpClient client)
    {
        Client = client;

        Writer = new StreamWriter(
            client.GetStream(),
            new UTF8Encoding(false),
            leaveOpen: true
        )
        {
            AutoFlush = true
        };
    }

    public async Task SendAsync(string message)
    {
        await WriteLock.WaitAsync();

        try
        {
            await Writer.WriteLineAsync(message);
        }
        finally
        {
            WriteLock.Release();
        }
    }
}
