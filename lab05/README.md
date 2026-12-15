# Lab05 — Sending & Receiving Email in C#

**Student:** Lê Gia Huy — 25520692  
**Course:** NT106 — Lập trình mạng căn bản  
**Domain:** `legiahuy25520692.nt106` (individual submission; confirm lecturer approval for deviation from `nhomX.nt106`).

## 1. Environment and build

- Windows 10/11 with .NET 10 SDK (check `dotnet --list-sdks`), classic Outlook, MDaemon and Windows Telnet Client.
- `Lab05.csproj` targets `net10.0-windows`; Visual Studio with .NET desktop development and .NET 10 support is optional. The project retains the uploaded template's `Directory.Build.props`, entry point and sidebar/embedded forms.
- From PowerShell in this folder:

```powershell
dotnet restore .\Lab05.csproj
dotnet build .\Lab05.csproj --no-incremental
dotnet run --project .\Lab05.csproj --no-build
```

Alternatively, use the original build/run workflow `bash run.sh` in Git Bash on Windows. The output path on Windows is redirected to `%LOCALAPPDATA%\dotnet-build\Lab05\bin\` by the original template. NuGet restore requires network access. MailKit 5.1.0 is pinned (MimeKit.Core is pulled transitively). The source was statically reviewed; no .NET SDK or Windows/MDaemon was available in the authoring environment, so restore/build and runtime verification remain required.

## 2. Requirement 1 — MDaemon + Outlook

1. Install MDaemon from the official site (https://mdaemon.com/), using a valid trial/license if necessary. The original handout uses a 2019 release; menus and licensing may differ. Do not expose this lab server to the internet.
2. Create domain `legiahuy25520692.nt106`, mail hostname `mail.legiahuy25520692.nt106`, and local mailboxes `admin`, `huy`, `test` in this domain. Follow the lab's administrator password instruction if required by the lecturer, only in an isolated disposable lab; use separate test passwords. No password is stored in source or report. Use the full email address when authenticating.
3. Enable SMTP TCP 25 and IMAP TCP 143 on loopback. Configure MDaemon to permit SMTP AUTH LOGIN and IMAP password authentication for the local lab. Require SMTP authentication for local sender accounts (check trusted IP/loopback exceptions so incorrect credentials cannot silently send). Restrict access to loopback/isolated lab, not public interfaces; no open relay. The original lab uses cleartext connections: only use disposable credentials here. If server policy requires TLS, do not weaken a production server; use a separate isolated lab instance or ask your lecturer for an approved configuration.
4. Confirm services from PowerShell:

```powershell
Test-NetConnection 127.0.0.1 -Port 25
Test-NetConnection 127.0.0.1 -Port 143
```

5. In **classic Outlook**, manually add `huy@legiahuy25520692.nt106` and `test@legiahuy25520692.nt106` using IMAP. Incoming server `127.0.0.1:143`, outgoing `127.0.0.1:25`, encryption None for this isolated exercise, SMTP authentication using the same mailbox credentials. SPA disabled. If the client blocks cleartext, use a classic client/version approved for the lab; do not use public accounts. Use IP directly so public DNS is unnecessary.
6. Send `Lab05 Outlook test` from huy to test and reply. Verify the recipient sees the correct subject/body. Capture domain/account list, Outlook settings, sent and received emails. Mask credentials.

## 3. Requirement 2 — Telnet

Enable Telnet Client in Windows Features (or administrator PowerShell: `Enable-WindowsOptionalFeature -Online -FeatureName TelnetClient -All`). Use a disposable lab password, never public credentials. Base64 is reversible; redact both encoded and plain credentials from screenshots. Generate Base64 locally in PowerShell, not an online encoder. Use the SMTP user address and password values from your local account.

```powershell
[Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes('huy@legiahuy25520692.nt106'))
# Replace the placeholder locally with the disposable test password:
[Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes('<LAB_PASSWORD>'))
```

SMTP: run `telnet 127.0.0.1 25` and type each command, waiting for the server reply. The lines in angle brackets below are placeholders, not commands to copy literally. Expect 220 greeting, 250 EHLO, 334 prompts, 235 successful AUTH, 250 acceptance of sender/recipient, 354 for DATA, 250 after the final dot, then 221 on QUIT.

```text
EHLO localhost
AUTH LOGIN
<BASE64_SENDER_EMAIL>
<BASE64_SENDER_PASSWORD>
MAIL FROM:<huy@legiahuy25520692.nt106>
RCPT TO:<test@legiahuy25520692.nt106>
DATA
From: huy@legiahuy25520692.nt106
To: test@legiahuy25520692.nt106
Subject: Lab05 Telnet SMTP

Hello from Telnet.
.
QUIT
```

IMAP: run `telnet 127.0.0.1 143`. Replace the password placeholder with the actual lab password (escape quotes/backslashes if used). Choose a valid message sequence number from the mailbox; if it is empty, send a test first. `EXAMINE` is read-only.

```text
a1 LOGIN "test@legiahuy25520692.nt106" "<LAB_PASSWORD>"
a2 LIST "" "*"
a3 EXAMINE INBOX
a4 FETCH 1 BODY[]
a5 LOGOUT
```

Expected: tagged OK replies, list of folders, EXISTS count, and fetched message headers/body. Use the actual sequence number of your SMTP test message instead of 1 if necessary. Capture both terminal sessions and the corresponding Outlook inbox, redacting credentials.

## 4. Requirements 3–5 — C# applications

| Exercise | Usage |
|---|---|
| Bài 01 | Enter sender (default huy), password, recipient (default test), subject and body. Send. A success notification means SMTP acceptance, not proof of delivery; check Outlook or Bài 02. |
| Bài 02 | Enter receiver account (default test) and password, Login. Inspect Total, Recent, subject, From and time. Select a message to read it. Refresh to reload; Logout clears mailbox and password. |
| Bài 03 | Login (default huy), browse Inbox and select a message. Open Compose, enter To/Subject/Body and Send. Receive a reply using Refresh. Logout clears credentials and drafts. |

`SmtpService` uses `System.Net.Mail.SmtpClient`, `NetworkCredential`, UTF-8 `MailMessage`, `SendMailAsync`. `ImapService` uses MailKit `ImapClient`, IMAP `STATUS RECENT` if available, read-only Inbox, UID search and `GetMessageAsync`; each operation connects, authenticates, fetches and disconnects. The UI session keeps credentials in a masked textbox until logout or form disposal. It does not maintain an IMAP socket. `Recent` can be zero even when unread mail exists; N/A indicates unsupported status. `InboxView` refreshes the ListView without duplicates. Operations have a 90-second timeout and show errors. Navigation is blocked while a request runs. Messages use plain text; HTML-only mail is displayed as literal source, not executed. Attachments, sent-folder storage and external mail delivery are intentionally not implemented (not required by the handout). The full inbox is loaded for small lab mailboxes, not optimized for large production accounts.

## 5. Verification checklist (run on Windows; all pending)

| ID | Action | Expected |
|---|---|---|
| TC01 | Outlook huy → test, reply | Both receive correct messages |
| TC02 | Telnet SMTP AUTH + DATA | 235 and final 250; Outlook receives |
| TC03 | Telnet IMAP EXAMINE + FETCH | OK and correct message |
| TC04 | Bài 01 valid send | SMTP accepted; recipient sees message |
| TC05 | Invalid address, external domain, blank password/subject/body | Validation error; no send |
| TC06 | Wrong SMTP password | Reject when server enforces AUTH; otherwise fix MDaemon policy |
| TC07 | Bài 02 valid login | Count and columns match inbox; message selection displays body |
| TC08 | Empty test mailbox | Total 0; empty list; no crash |
| TC09 | Refresh twice | No duplicate rows; new email appears |
| TC10 | Wrong IMAP password or stop server temporarily | Error; no false login or success |
| TC11 | Bài 03 login, read, compose, send, reply and refresh | All operations function; logout clears sensitive fields |
| TC12 | Vietnamese subject/body | Correct Unicode in Outlook and app |
| TC13 | Switch exercises and resize | No overlap at supported window size; fresh form after navigation |

Record actual Pass/Fail, screenshots and issue fixes in the report. Do not submit the placeholders as executed results. Suggested individual archive name (confirm class naming with lecturer): `[MaLop]-Lab5-25520692.zip`. The handout expects source code plus summary report, and awards 70% for core functionality and 30% for validation/code quality.
