# Lab 6 — FTP client

Lê Gia Huy · 25520692 · NT106.R12.2

Trên Linux, cài trình biên dịch C11, Make, Docker và Docker Compose. Chạy các lệnh sau từ thư mục đã giải nén. Cổng 21 và 30000–30009 trên localhost cần còn trống.

```sh
make
docker compose up -d
docker port vsftpd
./ftp_client 127.0.0.1 21 user pass
./ftp_client 127.0.0.1 21 user pass sample.txt
cmp ftpdata/user/sample.txt sample.txt
sha256sum ftpdata/user/sample.txt sample.txt
docker compose down
```

Chờ máy chủ sẵn sàng trước khi chạy client. Tệp mẫu 32 byte có sẵn trong `ftpdata/user/`. Container có thể đổi chủ sở hữu thư mục `ftpdata` khi khởi động. Chỉ dùng thư mục này cho dữ liệu thử nghiệm.

Cú pháp là `./ftp_client host port username password [filename]`. Không truyền tên tệp để chỉ liệt kê. Khi có tên tệp, client sẽ liệt kê rồi tải tệp vào thư mục hiện tại. Nếu tệp đích đã tồn tại, đổi tên hoặc di chuyển tệp đó trước khi thử lại. Client chỉ hỗ trợ IPv4 và PASV trên cùng địa chỉ IP với kênh điều khiển.

Nếu hai bản giống nhau, `cmp` trả mã 0 và không in thông báo. Client trả mã 0 khi thành công, 1 khi có lỗi kết nối, đăng nhập hoặc truyền tệp và 2 khi đối số không hợp lệ.

Để thử lỗi, thay mật khẩu bằng `wrong` để nhận phản hồi 530 hoặc tải `missing.txt` để nhận 550. FTP không mã hóa thông tin đăng nhập và mật khẩu có thể xuất hiện trong lịch sử lệnh. Chỉ sử dụng tài khoản thử nghiệm cục bộ.

Các kết quả trong báo cáo được ghi nhận khi chạy với vsFTPd trong Docker.
