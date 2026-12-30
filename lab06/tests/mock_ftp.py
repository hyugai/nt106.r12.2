#!/usr/bin/env python3
import socket
s=socket.socket(); s.setsockopt(socket.SOL_SOCKET,socket.SO_REUSEADDR,1); s.bind(('127.0.0.1',21210)); s.listen(1)
c,_=s.accept(); f=c.makefile('rwb', buffering=0)
def reply(x): f.write((x+'\r\n').encode())
reply('220 Test FTP server')
data=None
while True:
 line=f.readline()
 if not line: break
 cmd,_,arg=line.decode().strip().partition(' ')
 if cmd=='USER': reply('331 Password required')
 elif cmd=='PASS': reply('230 Logged in' if arg=='pass' else '530 Login incorrect')
 elif cmd=='TYPE': reply('200 Binary mode')
 elif cmd=='PASV':
  data=socket.socket(); data.bind(('127.0.0.1',0)); data.listen(1); port=data.getsockname()[1]; reply(f'227 Entering Passive Mode (127,0,0,1,{port//256},{port%256})')
 elif cmd in ('LIST','RETR'):
  if cmd=='RETR' and arg!='sample.txt': reply('550 File unavailable'); data.close(); continue
  reply('150 Opening data connection'); conn,_=data.accept(); conn.sendall(b'-rw-r--r-- 1 ftp ftp 12 Jan 01 00:00 sample.txt\r\n' if cmd=='LIST' else b'hello world\n'); conn.close(); data.close(); reply('226 Transfer complete')
 elif cmd=='QUIT': reply('221 Goodbye'); break
c.close(); s.close()
