#define _POSIX_C_SOURCE 200809L
#include <arpa/inet.h>
#include <netdb.h>
#include <signal.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <sys/socket.h>
#include <unistd.h>

static FILE *control;
static int ctrl;

static int connect_to(const char *host, const char *port) {
    struct addrinfo hints = {0}, *res, *p;
    int fd = -1;
    hints.ai_family = AF_INET;
    hints.ai_socktype = SOCK_STREAM;
    int e = getaddrinfo(host, port, &hints, &res);
    if (e) {
        fprintf(stderr, "Address: %s\n", gai_strerror(e));
        return -1;
    }
    for (p = res; p; p = p->ai_next) {
        fd = socket(p->ai_family, p->ai_socktype, p->ai_protocol);
        if (fd < 0)
            continue;
        if (connect(fd, p->ai_addr, p->ai_addrlen) == 0)
            break;
        close(fd);
        fd = -1;
    }
    freeaddrinfo(res);
    if (fd < 0)
        perror("connect");
    return fd;
}

static int response(char *out, size_t cap) {
    char line[2048], prefix[5];
    int code;
    if (!fgets(line, sizeof line, control)) {
        fprintf(stderr, "Control connection closed\n");
        return -1;
    }
    fputs(line, stdout);
    if (strlen(line) < 4 || sscanf(line, "%3d", &code) != 1)
        return -1;
    if (out && cap)
        snprintf(out, cap, "%s", line);
    // Phản hồi nhiều dòng kết thúc bằng cùng mã FTP theo sau bởi dấu cách.
    if (line[3] == '-') {
        snprintf(prefix, sizeof prefix, "%03d ", code);
        do {
            if (!fgets(line, sizeof line, control))
                return -1;
            fputs(line, stdout);
        } while (strncmp(line, prefix, 4));
    }
    return code;
}

static int command(const char *cmd, const char *arg) {
    char buf[2048];
    int n;
    if (arg)
        n = snprintf(buf, sizeof buf, "%s %s\r\n", cmd, arg);
    else
        n = snprintf(buf, sizeof buf, "%s\r\n", cmd);
    if (n < 0 || (size_t)n >= sizeof buf)
        return -1;
    if (!arg)
        printf("> %s\n", cmd);
    else if (strcmp(cmd, "PASS") == 0)
        printf("> PASS ********\n");
    else
        printf("> %s %s\n", cmd, arg);

    // Một lần gọi send có thể chỉ gửi được một phần lệnh.
    size_t pos = 0;
    while (pos < (size_t)n) {
        ssize_t k = send(ctrl, buf + pos, (size_t)n - pos, 0);
        if (k <= 0)
            return -1;
        pos += (size_t)k;
    }
    return 0;
}

static int valid(const char *s) { return *s && !strchr(s, '\r') && !strchr(s, '\n'); }

static int valid_port(const char *s) {
    if (!*s || strspn(s, "0123456789") != strlen(s))
        return 0;
    unsigned long n = strtoul(s, NULL, 10);
    return n > 0 && n <= 65535;
}

static int valid_filename(const char *name) {
    return valid(name) && !strchr(name, '/') && strcmp(name, ".") != 0 &&
           strcmp(name, "..") != 0;
}

// Mỗi lần gọi LIST hoặc RETR cần một kết nối dữ liệu mới.
static int transfer(const char *name) {
    char line[2048], host[32], port[8];
    unsigned a, b, c, d, p, q;
    int data, code, ok = 1;
    FILE *out = stdout;
    if (command("PASV", NULL) < 0 || response(line, sizeof line) != 227)
        return -1;
    // Phản hồi 227 chứa bốn byte địa chỉ IPv4 và hai byte cổng.
    int consumed = 0;
    char *v = strchr(line, '(');
    if (!v ||
        sscanf(v, "(%3u,%3u,%3u,%3u,%3u,%3u)%n", &a, &b, &c, &d, &p, &q, &consumed) != 6 ||
        !consumed || a > 255 || b > 255 || c > 255 || d > 255 || p > 255 || q > 255 ||
        p * 256 + q == 0) {
        fprintf(stderr, "Invalid PASV response\n");
        return -1;
    }
    snprintf(host, sizeof host, "%u.%u.%u.%u", a, b, c, d);
    snprintf(port, sizeof port, "%u", p * 256 + q);
    // Chỉ mở kênh dữ liệu tới máy chủ đang giữ kết nối điều khiển.
    struct sockaddr_in peer;
    socklen_t len = sizeof peer;
    struct in_addr advertised;
    if (getpeername(ctrl, (struct sockaddr *)&peer, &len) != 0 ||
        inet_pton(AF_INET, host, &advertised) != 1 ||
        advertised.s_addr != peer.sin_addr.s_addr) {
        fprintf(stderr, "PASV address differs from control server\n");
        return -1;
    }
    data = connect_to(host, port);
    if (data < 0)
        return -1;
    if (name) {
        out = fopen(name, "wbx");
        if (!out) {
            perror(name);
            close(data);
            return -1;
        }
    }
    const char *cmd = name ? "RETR" : "LIST";
    code = -1;
    if (command(cmd, name) == 0)
        code = response(NULL, 0);
    if (code != 125 && code != 150) {
        close(data);
        if (name) {
            fclose(out);
            remove(name);
        }
        return -1;
    }
    char buf[8192];
    ssize_t n;
    while ((n = read(data, buf, sizeof buf)) > 0) {
        if (fwrite(buf, 1, (size_t)n, out) != (size_t)n) {
            ok = 0;
            break;
        }
    }
    if (n < 0)
        ok = 0;
    close(data);
    if (name && fclose(out) != 0)
        ok = 0;
    // Sau khi đóng kênh dữ liệu, đọc xác nhận trên kênh điều khiển.
    code = response(NULL, 0);
    if (code != 226 && code != 250)
        ok = 0;
    if (!ok && name)
        remove(name);
    return ok ? 0 : -1;
}

int main(int argc, char **argv) {
    if (argc < 5 || argc > 6 || !valid(argv[1]) || !valid_port(argv[2]) || !valid(argv[3]) ||
        !valid(argv[4]) || (argc == 6 && !valid_filename(argv[5]))) {
        fprintf(stderr, "Usage: %s host port username password [filename]\n", argv[0]);
        return 2;
    }
    signal(SIGPIPE, SIG_IGN);
    ctrl = connect_to(argv[1], argv[2]);
    if (ctrl < 0)
        return 1;
    control = fdopen(ctrl, "r");
    if (!control) {
        close(ctrl);
        return 1;
    }
    int ok = 0, code;
    if (response(NULL, 0) != 220 || command("USER", argv[3]) < 0)
        goto done;
    code = response(NULL, 0);
    if (code == 331) {
        if (command("PASS", argv[4]) < 0 || response(NULL, 0) != 230)
            goto done;
    } else if (code != 230)
        goto done;
    // Chọn chế độ nhị phân, liệt kê thư mục rồi tải tệp nếu có tên tệp.
    if (command("TYPE", "I") < 0 || response(NULL, 0) != 200)
        goto done;
    if (transfer(NULL) < 0)
        goto done;
    if (argc == 6 && transfer(argv[5]) < 0)
        goto done;
    ok = 1;
    command("QUIT", NULL);
    response(NULL, 0);
done:
    fclose(control);
    return ok ? 0 : 1;
}
