"""Generate the Mivu petal mark as transparent PNG and multi-size Windows ICO."""
from pathlib import Path
import math
import struct
import zlib

ROOT = Path(__file__).parent
ASSETS = ROOT / "Assets"
ASSETS.mkdir(exist_ok=True)

def cubic(p0, p1, p2, p3, steps=48):
    return [tuple((1-t)**3*p0[k] + 3*(1-t)**2*t*p1[k] + 3*(1-t)*t*t*p2[k] + t**3*p3[k] for k in (0,1))
            for t in (i/steps for i in range(1, steps+1))]

outline = [(20.5,20.5)]
outline += cubic(outline[-1], (16,20.5), (10,21), (7,17))
outline += cubic(outline[-1], (2.5,11), (6.5,4), (13,4))
outline += cubic(outline[-1], (19,4), (21,9), (21,15))
outline += [(21,20), (20.5,20.5)]
shapes = [[(22+sx*(x-22),22+sy*(y-22)) for x,y in outline] for sx,sy in ((1,1),(-1,1),(1,-1),(-1,-1))]

def chunk(kind, data):
    return struct.pack(">I",len(data))+kind+data+struct.pack(">I",zlib.crc32(kind+data)&0xffffffff)

def png(size, samples=3):
    n = size*samples
    scale = n/44
    pixels = bytearray(n*n*4)
    for shape in shapes:
        points = [(x*scale,y*scale) for x,y in shape]
        for y in range(n):
            yy = y+.5
            intersections = []
            for (x1,y1),(x2,y2) in zip(points,points[1:]):
                if (y1 <= yy < y2) or (y2 <= yy < y1):
                    intersections.append(x1+(yy-y1)*(x2-x1)/(y2-y1))
            intersections.sort()
            for left,right in zip(intersections[::2],intersections[1::2]):
                for x in range(max(0,math.ceil(left-.5)),min(n,math.ceil(right-.5))):
                    t = min(1,max(0,(x+y)/(2*n)))
                    a,b = (168,107,255),(117,65,237)
                    pos=(y*n+x)*4
                    pixels[pos:pos+4]=bytes([round(a[k]*(1-t)+b[k]*t) for k in range(3)]+[255])
    rows = bytearray()
    for y in range(size):
        rows.append(0)
        for x in range(size):
            acc = [0,0,0]; count = 0
            for dy in range(samples):
                for dx in range(samples):
                    p=((y*samples+dy)*n+x*samples+dx)*4
                    if pixels[p+3]:
                        count += 1
                        for k in range(3): acc[k] += pixels[p+k]
            rows.extend([round(v/count) for v in acc]+[round(255*count/(samples*samples))] if count else [0,0,0,0])
    return b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',size,size,8,6,0,0,0))+chunk(b'IDAT',zlib.compress(rows,9))+chunk(b'IEND',b'')

sizes = (16,24,32,48,64,128,256)
images = [png(s) for s in sizes]
offset = 6+16*len(sizes)
entries = bytearray()
for size, image in zip(sizes,images):
    entries.extend(struct.pack('<BBBBHHII',size%256,size%256,0,0,1,32,len(image),offset))
    offset += len(image)
(ASSETS/'mivu.ico').write_bytes(struct.pack('<HHH',0,1,len(sizes))+entries+b''.join(images))
(ASSETS/'mivu-logo.png').write_bytes(png(512,2))
