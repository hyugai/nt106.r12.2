using System.Net.Sockets;
using System.Text;

namespace lab03.forms;

public class ClientSession : IAsyncDisposable
{
    public TcpClient Client { get; }
    private readonly StreamWriter writer;
    private readonly SemaphoreSlim writeLock = new(1, 1);
    private bool closed;

    public ClientSession(TcpClient client)
    {
        Client = client;
        writer = new StreamWriter(client.GetStream(), new UTF8Encoding(false), leaveOpen: true)
        {
            AutoFlush = true
        };
    }

    public async Task SendAsync(string message, CancellationToken token)
    {
        await writeLock.WaitAsync(token);
        try
        {
            if (!closed)
                await writer.WriteLineAsync(message.AsMemory(), token);
        }
        finally
        {
            writeLock.Release();
        }
    }

    public void Close()
    {
        closed = true;
        Client.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        Close();
        await writeLock.WaitAsync();
        try
        {
            await writer.DisposeAsync();
        }
        catch (IOException)
        {
        }
        catch (ObjectDisposedException)
        {
        }
        finally
        {
            writeLock.Release();
        }
    }
}
