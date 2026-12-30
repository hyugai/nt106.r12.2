# Lab 6 implementation and submission review

**Ready for individual submission.** The [source ZIP](Lab6-25520692.zip) contains the C program, Makefile, Docker Compose configuration, sample file and README. Lê Gia Huy confirmed MSSV 25520692 and individual work. The handout provides only a group naming example, so the archive omits the group segment. The class NT106.R12.2 comes from the repository path.

## Alignment with the handout

The [lab handout](<Lab 6-Tạo 1 ứng dụng FTP client.pdf>) specifies C TCP sockets. Section 6 requires connection, authentication, passive mode and listing. Section 4 also describes downloading. The command-line client covers all five steps. Section C recommends Forms and refers to Lab 05. It requires source code and explicitly waives the written report. Its 70% functionality and 30% validation and code quality weights apply to the program.

## Implementation

The client now uses explicit steps for formatting commands, checking filenames and running LIST before an optional RETR. Vietnamese comments explain the FTP reply and transfer sequence. The optional [mock server](tests/mock_ftp.py) stays in the workspace. The handout does not require a test suite, and neither the build nor the documented Docker run depends on it.

- [ftp_client.c](ftp_client.c) uses a control connection for commands and opens a new passive socket for each LIST and RETR. The client verifies the passive address matches the control server and checks port ranges. It requests binary mode, masks PASS in its output and refuses to overwrite local files.
- [docker-compose.yml](docker-compose.yml) binds only to localhost. The included [sample](ftpdata/user/sample.txt) is served from the FTP account's home directory. [README.md](README.md) includes build, server, test and shutdown commands.
- The [Vietnamese report](lab6_report.docx) and [PDF](lab6_report.pdf) contain the individual cover, evaluation table, environment, procedure, observed results, implementation details, three review answers and conclusion. The [reusable template](lab_template.docx) has editable tables and a repeatable exercise section.

## Verification on 30 December 2026

A fresh extraction of the five-file ZIP built without warnings and ran against Docker without the tests folder. Listing, downloading, byte comparison, password masking, failed authentication and missing-file cleanup passed. Five invalid filenames were rejected before connecting.

GCC built the C11 client with no warnings under -Wall -Wextra -Wpedantic. The final client ran against fauria/vsftpd, which reported vsFTPd 3.0.2. Testing used a separate working directory for downloads. The test container and network were removed afterward.

| Check | Result |
|---|---|
| [Port mappings](evidence/01-server.txt) | 21 and 30000–30009 bound to 127.0.0.1 |
| [Login and listing](evidence/02-session.txt) | 220, 331, 230, TYPE I accepted. LIST used port 30007 and returned sample.txt, followed by 226. The listing-only invocation also passed. |
| [Download verification](evidence/03-check.txt) | RETR used port 30000. All 32 bytes matched using cmp and SHA-256. QUIT received 221. |
| [Invalid password](evidence/04-failure.txt) | 530 and exit 1 before PASV |
| Missing file | 550 and exit 1. No partial file remained. |
| Existing destination | Exit 1. The existing file retained its original bytes. |
| Invalid input | Five invalid ports, a path traversal argument and a username containing CRLF all returned 2 before connection. |

The six PNGs in [evidence](evidence/) are terminal captures of saved Docker and client output. The report uses those captures. An earlier mock-server test used different sample data and is excluded from the report.

## Report assessment

**9.5/10** on the same editorial scale as the earlier 5/10 draft. This is an assessment of the optional report, independent of the course grade.

| Criterion | Score | Evidence |
|---|---:|---|
| FTP workflow | 2/2 | All five steps and two worked PASV port calculations |
| Review questions | 2/2 | Both connections, reply codes and PASV versus PORT |
| Implementation and reproducibility | 1.5/1.5 | Commands, sample input, code explanation and error handling |
| Results and evidence | 3/3 | Six screenshots, byte comparison, error cases and conclusion |
| Vietnamese presentation and completeness | 1/1.5 | Five rendered pages reviewed. Email, instructor and submission date were not supplied. The class is inferred. |

The editable report and PDF are separate from the source archive. The two-page template keeps placeholders for future use.
