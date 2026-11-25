namespace lab04.forms;

using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

internal sealed class Bai03 : Form
{
    private readonly WebView2 webView = new() { Dock = DockStyle.Fill, Margin = Padding.Empty };
    private readonly TextBox addressBox = new()
    {
        AccessibleName = "URL",
        Anchor = AnchorStyles.Left | AnchorStyles.Right,
        PlaceholderText = "https://example.com",
        Enabled = false
    };
    private readonly Button backButton = new() { Text = "‹", AccessibleName = "Quay lại", Enabled = false };
    private readonly Button forwardButton = new() { Text = "›", AccessibleName = "Tiến tới", Enabled = false };
    private readonly Button goButton = new() { Text = "Đ&i", AutoSize = true, Enabled = false };
    private readonly Button downloadButton = new() { Text = "&Tải HTML…", AutoSize = true, Enabled = false };
    private readonly Button sourceButton = new() { Text = "&Xem nguồn", AutoSize = true, Enabled = false };
    private readonly ToolStripStatusLabel status = new() { Text = "Đang khởi động trình duyệt…" };
    private readonly CancellationTokenSource lifetime = new();

    private ulong navigationId;
    private Uri? requestedAddress;
    private CoreWebView2WebResourceResponseView? documentResponse;
    private bool pageLoaded;
    private bool readingSource;

    public Bai03()
    {
        Text = "Lab 04 · Bài 03";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1060, 700);
        MinimumSize = new Size(660, 400);

        backButton.Width = 34;
        backButton.Click += (_, _) => webView.GoBack();
        forwardButton.Width = 34;
        forwardButton.Click += (_, _) => webView.GoForward();
        goButton.Click += GoButton_Click;
        downloadButton.Click += async (_, _) => await UseSourceAsync(save: true);
        sourceButton.Click += async (_, _) => await UseSourceAsync(save: false);
        AcceptButton = goButton;

        var toolbar = new TableLayoutPanel
        {
            AutoSize = true,
            ColumnCount = 6,
            Dock = DockStyle.Fill,
            Padding = new Padding(4)
        };
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.Controls.Add(backButton, 0, 0);
        toolbar.Controls.Add(forwardButton, 1, 0);
        toolbar.Controls.Add(addressBox, 2, 0);
        toolbar.Controls.Add(goButton, 3, 0);
        toolbar.Controls.Add(downloadButton, 4, 0);
        toolbar.Controls.Add(sourceButton, 5, 0);

        var statusBar = new StatusStrip { SizingGrip = false };
        statusBar.Items.Add(status);

        var layout = new TableLayoutPanel { ColumnCount = 1, RowCount = 3, Dock = DockStyle.Fill };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(webView, 0, 1);
        layout.Controls.Add(statusBar, 0, 2);
        Controls.Add(layout);

        Shown += Bai03_Shown;
        Disposed += (_, _) =>
        {
            lifetime.Cancel();
            lifetime.Dispose();
        };
    }

    private async void Bai03_Shown(object? sender, EventArgs e)
    {
        try
        {
            string userDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "NT106", "Lab04", "WebView2");
            CoreWebView2Environment environment = await CoreWebView2Environment.CreateAsync(userDataFolder: userDataFolder);
            if (IsDisposed)
                return;

            await webView.EnsureCoreWebView2Async(environment);
            if (IsDisposed)
                return;

            CoreWebView2 browser = webView.CoreWebView2;
            browser.NavigationStarting += Browser_NavigationStarting;
            browser.NavigationCompleted += Browser_NavigationCompleted;
            browser.WebResourceResponseReceived += Browser_ResponseReceived;
            browser.SourceChanged += (_, _) => addressBox.Text = browser.Source;
            browser.HistoryChanged += (_, _) =>
            {
                backButton.Enabled = browser.CanGoBack;
                forwardButton.Enabled = browser.CanGoForward;
            };
            browser.NewWindowRequested += (_, args) =>
            {
                args.Handled = true;
                if (WebAddress.TryParse(args.Uri, out Uri? address))
                    browser.Navigate(address.AbsoluteUri);
            };

            addressBox.Enabled = true;
            goButton.Enabled = true;
            addressBox.Focus();
            status.Text = "Nhập địa chỉ trang web.";
        }
        catch (WebView2RuntimeNotFoundException)
        {
            if (!IsDisposed)
                status.Text = "Cần cài Microsoft Edge WebView2 Runtime để mở trang web.";
        }
        catch (Exception ex) when (ex is COMException or IOException or InvalidOperationException or UnauthorizedAccessException)
        {
            if (!IsDisposed)
                status.Text = $"Không thể khởi động trình duyệt: {ex.Message}";
        }
    }

    private void GoButton_Click(object? sender, EventArgs e)
    {
        if (WebAddress.TryParse(addressBox.Text, out Uri? address))
        {
            webView.CoreWebView2.Navigate(address.AbsoluteUri);
            return;
        }

        status.Text = WebAddress.InvalidAddressMessage;
        addressBox.Focus();
    }

    private void Browser_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
    {
        if (!WebAddress.TryParse(e.Uri, out Uri? address))
        {
            e.Cancel = true;
            status.Text = WebAddress.InvalidAddressMessage;
            return;
        }

        navigationId = e.NavigationId;
        requestedAddress = address;
        documentResponse = null;
        pageLoaded = false;
        UpdateSourceButtons();
        status.Text = "Đang mở trang…";
    }

    private void Browser_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
    {
        if (e.NavigationId != navigationId)
            return;

        pageLoaded = e.IsSuccess;
        status.Text = e.HttpStatusCode >= 400
            ? $"HTTP {e.HttpStatusCode}"
            : e.IsSuccess ? "Đã mở trang." : $"Không thể mở trang: {e.WebErrorStatus}";
        UpdateSourceButtons();
    }

    private void Browser_ResponseReceived(object? sender, CoreWebView2WebResourceResponseReceivedEventArgs e)
    {
        if (documentResponse is not null || requestedAddress is null ||
            !WebAddress.TryParse(e.Request.Uri, out Uri? responseAddress) ||
            Uri.Compare(requestedAddress, responseAddress, UriComponents.HttpRequestUrl,
                UriFormat.SafeUnescaped, StringComparison.Ordinal) != 0 ||
            e.Response.StatusCode is < 200 or >= 300)
        {
            return;
        }

        // Iframes and fetches can use the same URL as the main document.
        CoreWebView2HttpRequestHeaders headers = e.Request.Headers;
        if (headers.Contains("Sec-Fetch-Dest") && headers.GetHeader("Sec-Fetch-Dest") != "document")
            return;

        documentResponse = e.Response;
    }

    private async Task UseSourceAsync(bool save)
    {
        if (!pageLoaded || readingSource || requestedAddress is null)
            return;

        ulong sourceNavigation = navigationId;
        Uri address = requestedAddress;
        CoreWebView2WebResourceResponseView? response = documentResponse;
        CancellationToken cancellationToken = lifetime.Token;
        readingSource = true;
        UpdateSourceButtons();
        status.Text = "Đang đọc mã nguồn HTML…";

        try
        {
            HtmlResponse html = await ReadSourceAsync(address, response, cancellationToken);
            if (IsDisposed || sourceNavigation != navigationId)
                return;

            if (save)
            {
                string? destination = HtmlFile.ChooseDestination(this);
                if (destination is null)
                {
                    status.Text = "Đã hủy lưu tệp.";
                    return;
                }

                await HtmlFile.SaveAsync(destination, html.Bytes, cancellationToken);
                if (!IsDisposed && sourceNavigation == navigationId)
                    status.Text = "Đã lưu tệp HTML.";
            }
            else
            {
                status.Text = "Đã đọc mã nguồn HTML.";
                new Bai03Source(address, html.Source).Show(this);
            }
        }
        catch (Exception ex) when (ex is COMException or IOException or UnauthorizedAccessException
            or InvalidOperationException or HttpRequestException or OperationCanceledException or ArgumentException or JsonException)
        {
            if (!IsDisposed && sourceNavigation == navigationId)
                status.Text = $"Không thể đọc hoặc lưu mã nguồn: {ex.Message}";
        }
        finally
        {
            readingSource = false;
            if (!IsDisposed)
                UpdateSourceButtons();
        }
    }

    private async Task<HtmlResponse> ReadSourceAsync(Uri address, CoreWebView2WebResourceResponseView? response,
        CancellationToken cancellationToken)
    {
        string documentType = await webView.CoreWebView2.ExecuteScriptAsync("document.contentType");
        if (documentType is not ("\"text/html\"" or "\"application/xhtml+xml\""))
            throw new InvalidOperationException("Trang hiện tại không phải là tài liệu HTML.");

        if (response is not null)
        {
            string charsetJson = await webView.CoreWebView2.ExecuteScriptAsync("document.characterSet");
            string? charset = JsonSerializer.Deserialize<string>(charsetJson);
            Encoding encoding = string.IsNullOrEmpty(charset) ? Encoding.UTF8 : Encoding.GetEncoding(charset);
            using Stream? stream = await response.GetContentAsync();
            if (stream is not null)
            {
                using var buffer = new MemoryStream();
                await Task.Run(() => stream.CopyTo(buffer), cancellationToken);
                byte[] bytes = buffer.ToArray();
                buffer.Position = 0;
                using var reader = new StreamReader(buffer, encoding, detectEncodingFromByteOrderMarks: true);
                return new HtmlResponse(bytes, reader.ReadToEnd());
            }
        }

        // A page restored from browser history may have no response event.
        return await HtmlClient.GetAsync(address, cancellationToken);
    }

    private void UpdateSourceButtons()
    {
        downloadButton.Enabled = pageLoaded && !readingSource;
        sourceButton.Enabled = downloadButton.Enabled;
    }
}
