namespace lab04;

using System.Net;

internal sealed record HtmlResponse(byte[] Bytes, string Source);

internal static class HtmlClient
{
    private static readonly HttpClient Client = new(new SocketsHttpHandler
    {
        AutomaticDecompression = DecompressionMethods.All,
        UseCookies = false
    })
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

    public static async Task<HtmlResponse> GetAsync(Uri address, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await Client.GetAsync(address, cancellationToken);
        response.EnsureSuccessStatusCode();

        byte[] bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        string source = await response.Content.ReadAsStringAsync(cancellationToken);
        return new HtmlResponse(bytes, source);
    }
}
