# WinForms development over Samba — openSUSE ↔ Windows 10 KVM

## Goal

Keep **one project working tree on openSUSE Tumbleweed**, open that same tree as an SMB mapped drive in **Windows 10 KVM**, edit C# logic on Linux, and use **Visual Studio on Windows** to design, build, run, and debug WinForms. File edits are shared immediately at the filesystem level; Git push/pull is **not** needed to transfer changes between the two systems.

```text
openSUSE host                        Windows 10 guest (libvirt NAT)
~/Projects/lab02/  ── Samba/SMB ──> Z:\lab02\
  ├── *.cs, *.csproj                    ├── Visual Studio Designer
  ├── Forms/                             ├── dotnet build / dotnet run
  └── Logic/                             └── debugger
```

> Assumptions: the project resides under `~/Projects/`, Samba shares that **parent** directory as `[Projects]`, and libvirt's default gateway is `192.168.122.1`. Adapt paths, share names, and addresses to the real configuration. If sharing only `~/Projects/lab02` as `[lab02]`, the Windows path is `Z:\`, not `Z:\lab02`.

## One-time setup

### 1. Prepare the Linux directory

```bash
mkdir -p ~/Projects/lab02
realpath ~/Projects/lab02
ls -ld ~/Projects ~/Projects/lab02
```

Place your existing solution and project files there. Keep the project owned/writable by your regular Linux account.

### 2. Install Samba and create credentials

```bash
sudo zypper install samba samba-client
sudo smbpasswd -a "$USER"
sudo smbpasswd -e "$USER"
```

Use a distinct Samba password if desired. The Samba daemon runs as a privileged system service; ordinary project editing does not require `sudo`.

### 3. Set up the share

```bash
sudo cp /etc/samba/smb.conf /etc/samba/smb.conf.bak
sudo nano /etc/samba/smb.conf
```

Append a share definition, replacing **YOUR_USERNAME**:

```ini
[Projects]
    path = /home/YOUR_USERNAME/Projects
    browseable = yes
    read only = no
    valid users = YOUR_USERNAME
    create mask = 0644
    directory mask = 0755
    change notify = yes
    kernel change notify = yes
```

`change notify` / `kernel change notify` are usually already enabled; specifying them does **not** guarantee automatic File Explorer refresh. Do not add `guest ok = yes` or expose this share to untrusted networks.

```bash
testparm -s
sudo systemctl enable --now smb
sudo systemctl restart smb
systemctl status smb
```

### 4. Confirm the libvirt guest network

```bash
sudo virsh net-list --all
ip -4 addr show virbr0
```

Use **Virtual network: default (NAT)** for the Windows VM. Typical host address: `192.168.122.1`; obtain your real value rather than assuming it.

### 5. Restrict SMB access to the guest network

If `firewalld` is running, inspect the zone:

```bash
sudo firewall-cmd --get-zone-of-interface=virbr0
```

If the result is `libvirt` and the subnet really is `192.168.122.0/24`:

```bash
sudo firewall-cmd --permanent --zone=libvirt \
  --add-rich-rule='rule family="ipv4" source address="192.168.122.0/24" port port="445" protocol="tcp" accept'
sudo firewall-cmd --reload
```

If you have a different firewall zone or VM subnet, change those values. Keep TCP 445 restricted to the VM network.

### 6. Connect in Windows 10

In **PowerShell**:

```powershell
Test-NetConnection 192.168.122.1 -Port 445
```

Expected: `TcpTestSucceeded : True`.

In File Explorer, open `\\192.168.122.1\Projects` and authenticate with your Samba account. Then **This PC → Map network drive**, select `Z:`, enter `\\192.168.122.1\Projects`, and optionally select **Reconnect at sign-in**.

Result: Linux `~/Projects/lab02` corresponds to Windows `Z:\lab02`.

### 7. Verify both write directions

On Linux:

```bash
echo 'Linux to Windows' > ~/Projects/lab02/from-linux.txt
```

On Windows PowerShell:

```powershell
Get-Content Z:\lab02\from-linux.txt
Set-Content Z:\lab02\from-windows.txt 'Windows to Linux'
```

On Linux:

```bash
cat ~/Projects/lab02/from-windows.txt
```

The files should be accessible without syncing or copying.

## Daily development workflow

1. On **openSUSE**, edit application logic, validation, and shared C# source in `~/Projects/lab02`.
2. On **Windows**, open `Z:\lab02\lab02.sln` (or `.csproj`) in Visual Studio. Use the WinForms Designer for form layout and event wiring.
3. Save edits before switching editors. Visual Studio may need to reload an externally changed document or refresh Solution Explorer when a new file appears.
4. On **Windows**, run `dotnet build` / `dotnet run`, or build/debug with Visual Studio (`Ctrl+Shift+B` / `F5`). WinForms GUIs run on Windows, not natively on Linux.
5. Use Git on the **Linux host** for version history, but do not run concurrent Git or build operations against the same working tree from both OSes.
6. Avoid manually editing `*.Designer.cs`; let Visual Studio generate and maintain the designer files.

Typical Windows PowerShell:

```powershell
cd Z:\lab02
dotnet build
dotnet run
```

Suggested `.gitignore` entries:

```gitignore
bin/
obj/
.vs/
*.user
```

## Bug reports and fixes

### BUG-01 — Files created on Linux appear in Windows only after pressing F5

**Observed:** `touch ~/Projects/lab02/foo.sh` creates a file that Windows can see after refreshing File Explorer, but it does not appear automatically.

**Diagnosis:** Data sharing works; Explorer's live directory change notifications/refresh may be delayed or absent. This is **not** a Git-sync problem.

**Checks:**

```bash
testparm -sv 2>/dev/null | grep -Ei 'change notify|kernel change notify'
findmnt -T ~/Projects/lab02 -o TARGET,FSTYPE,SOURCE
sudo zypper install inotify-tools
inotifywait -m -e create,delete,modify ~/Projects/lab02
```

In a second Linux terminal, create a file in the watched directory and check whether inotify records `CREATE`. Also compare Windows File Explorer with `dir Z:\lab02` in Command Prompt.

**Attempted mitigation:** Check that `change notify = yes` and `kernel change notify = yes` apply to the share; validate with `testparm -s`, restart Samba, and reconnect `Z:`. They may already be on by default and are **not a guaranteed fix**.

**Status:** File visibility after **F5** was confirmed; automatic refresh was **not confirmed fixed**. Manual refresh is an acceptable workaround; test Visual Studio's external-file detection separately under **Tools → Options → Environment → Documents**.

### BUG-02 — `dotnet run`: `Access is denied` when starting `Z:\lab02\bin\Debug\net10.0-windows\lab02.exe`

**Observed:** Build output existed on the SMB share, but Windows could not start the executable directly.

**Tried:** `chmod u+x` on the Linux-side `.exe`; it **did not fix** execution in the reported setup.

**Confirmed working fix:** Add the following line **only inside the development share section** of `/etc/samba/smb.conf`:

```ini
[Projects]
    # retain the existing share settings
    acl allow execute always = yes
```

Then:

```bash
testparm -s
sudo systemctl restart smb
```

Reconnect the Windows share if necessary and retry `dotnet run`. **The user confirmed the application ran after this Samba configuration change.**

**Security:** This relaxes Samba's Unix execute-bit check for clients in this share. Restrict access to authenticated users and the private VM network; do **not** put it in `[global]` or use it for public shares. An alternative is to build and execute on the guest's local `C:` drive while continuing to edit source over SMB.

### BUG-03 — Linux editor marks `Form` as unresolved

**Observed:** `public partial class Bai01 : Form` displayed `The type or namespace name 'Form' could not be found` in the Linux editor.

**First check:** Add, when needed:

```csharp
using System.Windows.Forms;
```

**Project requirements:** Inspect `.csproj` for Windows target and WinForms settings:

```xml
<PropertyGroup>
  <TargetFramework>net10.0-windows</TargetFramework>
  <UseWindowsForms>true</UseWindowsForms>
  <EnableWindowsTargeting>true</EnableWindowsTargeting>
</PropertyGroup>
```

Then `dotnet restore` / `dotnet build`. If compilation works but the editor still shows the error, investigate the Linux C# language server/project loading; don't infer a compilation failure from editor diagnostics alone.

**Status:** Fix proposed, **not confirmed** in the conversation.

### BUG-04 — Samba requires root privileges

**Observed:** Starting `smbd` manually required elevated privileges.

**Fix:** Manage the daemon via systemd instead of launching it manually:

```bash
sudo systemctl enable --now smb
systemctl status smb
```

Root is needed for service management, **not** daily source editing. **Status:** Explanation/standard configuration; not independently retested.

### BUG-05 — Windows cannot connect to share / credentials fail

**Network checks:**

```powershell
Test-NetConnection 192.168.122.1 -Port 445
net use
```

**Host checks:**

```bash
systemctl status smb
testparm -s
smbclient //localhost/Projects -U "$USER" -c 'ls'
namei -l ~/Projects/lab02
sudo journalctl -u smb -n 50 --no-pager
```

If port 445 is blocked, inspect the firewall rule. If connection succeeds but access fails, check Samba credentials (`sudo smbpasswd -a "$USER"`), Linux file permissions, and any AppArmor restrictions. **Status:** General troubleshooting, not a confirmed bug in this setup.

### BUG-06 — Visual Studio slow or doesn't detect Linux-created `.cs` files

**Symptoms:** Network share metadata activity may be slower than local storage; Visual Studio may not immediately refresh newly created files or detect externally modified open documents.

**Checks / remedies:**
- Enable external file change detection where offered in **Tools → Options → Environment → Documents**.
- Save both editors' buffers; reload externally modified files when prompted.
- For new files, refresh Solution Explorer or reopen the SDK-style project.
- If builds are too slow or execution is restricted, put build output on local Windows storage (`C:`) while keeping source on `Z:`; test the simple setup first.

**Status:** Precautionary troubleshooting; no confirmed performance failure.

## Diagnostics cheat sheet

| Question | openSUSE command | Windows command |
|---|---|---|
| Is Samba running? | `systemctl status smb` | — |
| Is share configured? | `testparm -s` | `net use` |
| Can the client connect? | `ip -4 addr show virbr0` | `Test-NetConnection 192.168.122.1 -Port 445` |
| Does SMB list files? | `smbclient //localhost/Projects -U "$USER" -c 'ls'` | `dir Z:\lab02` |
| Is the path correct? | `realpath ~/Projects/lab02` | `Get-ChildItem Z:\lab02` |
| Why permission denied? | `namei -l ~/Projects/lab02`; Samba logs | Try executable from `C:`; examine error |
| Are notifications reaching Linux? | `inotifywait -m ~/Projects/lab02` | Compare auto refresh vs F5 |

## Known working state vs unresolved

| Capability | State |
|---|---|
| Linux-created files accessible in Windows after F5 | **Confirmed** |
| Windows `.exe` runs directly from SMB after `acl allow execute always = yes` | **Confirmed** |
| Automatic File Explorer refresh without F5 | **Not confirmed** |
| Linux editor's `Form` resolution issue fixed | **Not confirmed** |
| Visual Studio F5 debugger runs from SMB | **Not confirmed** |

## Safety and scope

- Samba is limited to the libvirt-private network and authenticated account; do not publicly expose port 445.
- The execute-ACL workaround applies **only to the development share**, not every Samba share.
- A shared filesystem does not prevent simultaneous editing conflicts. Use one editor to save each file at a time.
- Consider a supported Windows version for long-term development: standard Windows 10 support ended in October 2025.
