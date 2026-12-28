from pathlib import Path
import math
import wave
import struct

OUT = Path(__file__).parent / 'Assets'
OUT.mkdir(parents=True, exist_ok=True)
RATE = 44100


def make(name, duration, freq_a, freq_b, volume, decay):
    samples = []
    phase = 0.0
    count = int(duration * RATE)
    for i in range(count):
        t = i / RATE
        position = i / count
        freq = freq_a + (freq_b - freq_a) * position
        phase += 2 * math.pi * freq / RATE
        attack = min(1.0, t / 0.018)
        envelope = attack * (1 - position) ** decay
        tone = math.sin(phase) + 0.17 * math.sin(2 * phase)
        samples.append(round(32767 * volume * envelope * tone))
    with wave.open(str(OUT / (name + '.wav')), 'wb') as wav:
        wav.setnchannels(1)
        wav.setsampwidth(2)
        wav.setframerate(RATE)
        wav.writeframes(struct.pack('<' + 'h' * len(samples), *samples))


make('appear', 0.20, 630, 690, 0.10, 2.8)
make('correct', 0.26, 650, 860, 0.12, 2.3)
make('wrong', 0.25, 360, 290, 0.10, 2.7)
