"""Windows x64, FrameRing.cs v2. Input must already exist."""
import ctypes as c
import os
import struct
import time

import cv2
import numpy as np

k = c.WinDLL('kernel32', use_last_error=True)
for name, args in {
    'OpenFileMappingW': [c.c_uint, c.c_int, c.c_wchar_p],
    'CreateFileMappingW': [c.c_void_p, c.c_void_p, c.c_uint, c.c_uint, c.c_uint, c.c_wchar_p],
    'MapViewOfFile': [c.c_void_p, c.c_uint, c.c_uint, c.c_uint, c.c_size_t],
    'UnmapViewOfFile': [c.c_void_p], 'CloseHandle': [c.c_void_p],
}.items():
    fn = getattr(k, name)
    fn.argtypes = args
    fn.restype = c.c_void_p

HEADER = 4096
MAGIC = 0x3142524C
OUTPUT: str = 'LunaBridgeBackgroundFrames'


class Ring:
    def __init__(self, source=None, size=None):
        self.writer = source is None
        self.ptr = 0
        self.handle = None
        if self.writer:
            if size is None or any(n < 2 or n > 8192 or n%2 for n in size):
                raise ValueError('Missing output size')
            w, h = size
            length = HEADER + w*h*6
            handle = k.CreateFileMappingW(-1, None, 4, 0, length, OUTPUT)
            if handle and c.get_last_error() == 183:
                k.CloseHandle(handle)
                raise FileExistsError(OUTPUT)
        else:
            handle = k.OpenFileMappingW(4, False, source)
        if not handle:
            raise c.WinError(c.get_last_error())
        try:
            if self.writer:
                self.map(handle, length, 2)
                struct.pack_into('<7i', self.buf, 0, MAGIC, 2, w, h, w, w*h*3//2, 4)
                struct.pack_into('<i4xq', self.buf, 56, os.getpid(), time.time_ns()//1000000)
            else:
                self.map(handle, HEADER, 4)
                magic, version, w, h, stride, count, slots = struct.unpack_from('<7i', self.buf)
                if not (magic == MAGIC and version in (1, 2) and 2 <= w <= stride <= 8192
                        and 2 <= h <= 4320 and not (w%2 or h%2) and 2 <= slots <= 16
                        and count == stride*h*3//2):
                    raise ValueError('Invalid FrameRing header')
                self.geometry = bytes(self.buf[:28])
                self.close()
                self.map(handle, HEADER + slots*count, 4)
                self.stride, self.slots = stride, slots
            self.size = w, h
            self.count = w*h*3//2 if self.writer else count
            self.seq = 0
            self.handle = handle
        except BaseException:
            self.close()
            k.CloseHandle(handle)
            raise

    def map(self, handle, length, access):
        self.ptr = k.MapViewOfFile(handle, access, 0, 0, length)
        if not self.ptr:
            raise c.WinError(c.get_last_error())
        self.buf = (c.c_ubyte * length).from_address(self.ptr)

    def close(self):
        if self.ptr:
            k.UnmapViewOfFile(self.ptr)
            self.ptr = 0
            self.buf = (c.c_ubyte * 0)()
        if self.handle:
            k.CloseHandle(self.handle)
            self.handle = None

    def read(self):
        if bytes(self.buf[:28]) != self.geometry:
            raise RuntimeError('Ring geometry changed; restart tool')
        seq, stamp, index = struct.unpack_from('<3q', self.buf, 32)
        if seq <= 0 or seq == self.seq:
            return None
        offset = HEADER + (seq-1)%self.slots*self.count
        raw = c.string_at(self.ptr + offset, self.count)
        if seq != struct.unpack_from('<q', self.buf, 32)[0] or bytes(self.buf[:28]) != self.geometry:
            return None
        self.seq = seq
        nv = np.frombuffer(raw, np.uint8).reshape(-1, self.stride)[:, :self.size[0]]
        return cv2.cvtColor(nv, cv2.COLOR_YUV2BGR_NV12), stamp, index

    def write(self, image, stamp, index):
        if not self.ptr or not self.writer or image.shape[:2] != self.size[::-1]:
            raise ValueError('Wrong ring or frame size')
        data = cv2.cvtColor(image, cv2.COLOR_BGR2YUV_I420).ravel()
        uv = data[self.count*2//3:]
        uv[:] = uv.reshape(2, -1).T.flatten()
        c.memmove(self.ptr + HEADER + self.seq%4*self.count, data.ctypes.data, self.count)
        struct.pack_into('<2q', self.buf, 40, stamp, index)
        self.seq += 1
        c.c_longlong.from_address(self.ptr+32).value = self.seq
