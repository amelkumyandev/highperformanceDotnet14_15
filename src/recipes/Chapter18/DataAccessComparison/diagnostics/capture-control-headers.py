import socket
import struct

# Retain TCP header metadata only, with timestamps attached by the Linux kernel.
SO_TIMESTAMPNS = 35
with socket.socket(socket.AF_PACKET, socket.SOCK_RAW, socket.htons(0x0003)) as capture:
    capture.bind(("eth0", 0))
    capture.setsockopt(socket.SOL_SOCKET, SO_TIMESTAMPNS, 1)
    capture.setsockopt(socket.SOL_SOCKET, socket.SO_RCVBUF, 2**20)
    print("READY", flush=True)
    print("UnixNs,SourcePort,DestinationPort,Sequence,Ack,PayloadBytes", flush=True)
    while True:
        frame, ancillary, _, _ = capture.recvmsg(128, 128)
        if len(frame) < 54 or frame[12:14] != b"\x08\x00" or frame[23] != 6:
            continue
        offset = 14 + (frame[14] & 15) * 4
        if len(frame) < offset + 20:
            continue
        source, target, sequence, ack = struct.unpack_from("!HHII", frame, offset)
        if source != 1433 and target != 1433:
            continue
        ip_length, = struct.unpack_from("!H", frame, 16)
        payload = ip_length - (offset - 14) - ((frame[offset + 12] >> 4) * 4)
        if payload <= 0:
            continue
        timestamp = next(
            (value for level, kind, value in ancillary if level == socket.SOL_SOCKET and kind == SO_TIMESTAMPNS),
            None,
        )
        if timestamp is None:
            raise RuntimeError("Missing the packet timestamp from the kernel")
        seconds, nanos = struct.unpack("@ll", timestamp)
        print(f"{seconds*1_000_000_000+nanos},{source},{target},{sequence},{ack},{payload}", flush=True)
