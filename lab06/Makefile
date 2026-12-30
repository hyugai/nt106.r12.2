CC = cc
CFLAGS = -std=c11 -Wall -Wextra -Wpedantic -O2
all: ftp_client
ftp_client: ftp_client.c
	$(CC) $(CFLAGS) -o $@ $<
clean:
	rm -f ftp_client
.PHONY: all clean
