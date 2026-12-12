import csv
import hashlib
import selectors
import signal
import socket
import struct
import sys
import time

SO_TIMESTAMPNS = 35
SOL_PACKET = 263
PACKET_STATISTICS = 6
addresses = {"eth0": 15433, "docker0": 1433}
selector = selectors.DefaultSelector()
clocks = []
running = True

def stop(*_):
    global running
    running = False

def clock():
    start = time.monotonic_ns()
    utc = time.time_ns()
    end = time.monotonic_ns()
    clocks.append((utc, start, end))

signal.signal(signal.SIGTERM, stop)
signal.signal(signal.SIGINT, stop)
for interface, port in addresses.items():
    client = socket.socket(socket.AF_PACKET, socket.SOCK_RAW, socket.htons(3))
    client.bind((interface, 0))
    client.setsockopt(socket.SOL_SOCKET, SO_TIMESTAMPNS, 1)
    client.setsockopt(socket.SOL_SOCKET, socket.SO_RCVBUF, 2**21)
    selector.register(client, selectors.EVENT_READ, (interface, port))
clock()
print("READY", flush=True)
writer = csv.writer(sys.stdout, lineterminator="\n")
writer.writerow(["Interface", "UnixNs","SourcePort","DestinationPort","Sequence","Ack","PayloadBytes","Tag"])
sample = time.monotonic()
while running:
    for key, _ in selector.select(timeout=0.1):
        frame, data, _, _ = key.fileobj.recvmsg(2048,128)
        interface, port = key.data
        if len(frame) < 54 or frame[12:14] != b"\x08\x00" or frame[23] != 6:
            continue
        offset = 14 + (frame[14] & 15) * 4
        if len(frame) < offset + 20:
            continue
        src, dst, sequence, ack = struct.unpack_from("!HHII", frame, offset)
        if port not in (src,dst):
            continue
        length, = struct.unpack_from("!H", frame, 16)
        start = offset + ((frame[offset+12] >> 4) * 4)
        end = length + 14
        if end <= start:
            continue
        stamp, = [v for l,t,v in data if (l,t)==(socket.SOL_SOCKET, SO_TIMESTAMPNS)]
        sec,ns=struct.unpack("@ll",stamp)
        tag = hashlib.sha256(frame[start:end]).hexdigest()[:24] if end<=len(frame) else ""
        writer.writerow([interface,sec*10**9+ns,src,dst,sequence,ack,end-start,tag])
    if time.monotonic() - sample >= 0.2:
        clock()
        sample=time.monotonic()
clock()
for key in selector.get_map().values():
    raw = key.fileobj.getsockopt(SOL_PACKET, PACKET_STATISTICS, 8)
    print("STATS",key.data[0],*struct.unpack("II",raw))
for sample in clocks:
    print("CLOCK",*sample)

