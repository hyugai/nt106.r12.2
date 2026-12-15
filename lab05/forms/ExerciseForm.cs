namespace Lab05.forms;

// Shared async operation lifecycle; menu keeps the original embedded-form approach.
public class ExerciseForm : Form
{
    private CancellationTokenSource? operation;
    public bool IsBusy => operation != null;

    public ExerciseForm()
    {
        Disposed += (_, _) => operation?.Cancel();
    }

    protected async Task RunOperationAsync(Label status, string activity,
        Func<CancellationToken, Task> action)
    {
        if (IsBusy || IsDisposed) return;
        using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(90));
        operation = cancellation;
        Enabled = false;
        UseWaitCursor = true;
        status.Text = activity;
        try { await action(cancellation.Token); }
        catch (OperationCanceledException)
        {
            if (!IsDisposed && !Disposing)
                status.Text = "Operation cancelled or timed out. Check the server before retrying.";
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
            {
                status.Text = "Failed: " + ex.Message;
                MessageBox.Show(this, ex.Message, "Lab05 – Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            operation = null;
            if (!IsDisposed && !Disposing)
            {
                Enabled = true;
                UseWaitCursor = false;
            }
        }
    }
}
