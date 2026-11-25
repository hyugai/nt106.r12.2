namespace lab04;

internal static class HtmlFile
{
    public static string? ChooseDestination(IWin32Window owner)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Tệp HTML (*.html;*.htm)|*.html;*.htm",
            DefaultExt = "html",
            FileName = "index.html",
            Title = "Lưu trang HTML"
        };
        return dialog.ShowDialog(owner) == DialogResult.OK ? dialog.FileName : null;
    }

    public static async Task SaveAsync(string path, byte[] content, CancellationToken cancellationToken = default)
    {
        string destination = Path.GetFullPath(path);
        string temporaryPath = Path.Combine(Path.GetDirectoryName(destination)!, Path.GetRandomFileName());

        var output = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            bufferSize: 8192, useAsync: true);
        try
        {
            await using (output)
            {
                await output.WriteAsync(content, cancellationToken);
            }

            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporaryPath, destination, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }
}
