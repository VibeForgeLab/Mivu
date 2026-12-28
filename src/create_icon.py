from pathlib import Path
import math
import struct
import zlib

SIZE = 64
SAMPLES = 4


def rounded_square(x, y):
    x, y = abs(x - 32), abs(y - 32)
    if x <= 20 or y <= 20:
        return x <= 29 and y <= 29
    return (x - 20) ** 2 + (y - 20) ** 2 <= 9 ** 2


def petal(x, y, cx, cy, angle, rx, ry):
    a = math.radians(angle)
    dx, dy = x - cx, y - cy
    u = dx * math.cos(a) + dy * math.sin(a)
    v = -dx * math.sin(a) + dy * math.cos(a)
    return (u / rx) ** 2 + (v / ry) ** 2 <= 1


rows = []
for y in range(SIZE):
    row = bytearray([0])
    for x in range(SIZE):
        sum_r = sum_g = sum_b = sum_a = 0
        for sy in range(SAMPLES):
            for sx in range(SAMPLES):
                px = x + (sx + .5) / SAMPLES
                py = y + (sy + .5) / SAMPLES
                if not rounded_square(px, py):
                    continue
                t = (px + py) / (2 * SIZE)
                r = 73 * (1 - t) + 141 * t
                g = 89 * (1 - t) + 76 * t
                b = 217 * (1 - t) + 211 * t
                if any((
                    petal(px, py, 32, 19, -12, 6.7, 11),
                    petal(px, py, 32, 45, -12, 6.7, 11),
                    petal(px, py, 19, 32, 12, 11, 6.7),
                    petal(px, py, 45, 32, 12, 11, 6.7),
                )):
                    r, g, b = 245, 249, 255
                if (px - 32) ** 2 + (py - 32) ** 2 <= 6.5 ** 2:
                    r, g, b = 182, 241, 218
                sum_r += r
                sum_g += g
                sum_b += b
                sum_a += 1
        if sum_a:
            row.extend((round(sum_r / sum_a), round(sum_g / sum_a), round(sum_b / sum_a), round(255 * sum_a / SAMPLES ** 2)))
        else:
            row.extend((0, 0, 0, 0))
    rows.append(bytes(row))


def chunk(name, data):
    return struct.pack('>I', len(data)) + name + data + struct.pack('>I', zlib.crc32(name + data) & 0xFFFFFFFF)


png = b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('>IIBBBBB', SIZE, SIZE, 8, 6, 0, 0, 0)) + chunk(b'IDAT', zlib.compress(b''.join(rows))) + chunk(b'IEND', b'')
output = Path(__file__).parent / 'Assets' / 'mivu.ico'
output.parent.mkdir(parents=True, exist_ok=True)
output.write_bytes(struct.pack('<HHH', 0, 1, 1) + struct.pack('<BBBBHHII', SIZE, SIZE, 0, 0, 1, 32, len(png), 22) + png)
