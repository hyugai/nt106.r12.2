namespace Lab05.models;

internal sealed record EmailItem(string Subject, string From, DateTimeOffset Date, string Body);
internal sealed record InboxSnapshot(int Total, int? Recent, IReadOnlyList<EmailItem> Messages);
