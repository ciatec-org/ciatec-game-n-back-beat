#!/usr/bin/env python3
"""Sintetiza os 5 sons não musicais do StimulusBank (L-40): gota, tambor, toc, chocalho e assobio.

Só usa a biblioteca padrão do Python. Os WAV saem mono, 44,1 kHz, 16 bits.
Uso: python3 synthesize_stimuli.py [pasta_de_saida]
Padrão da saída: Assets/_Project/Audio/Stimuli na raiz do repositório, não importa de onde o script é rodado.
"""
import math
import random
import struct
import sys
import wave
from pathlib import Path

RATE = 44100
REPO_ROOT = Path(__file__).resolve().parents[2]
DEFAULT_OUT = REPO_ROOT / "Assets" / "_Project" / "Audio" / "Stimuli"
PEAK = 0.4          # ~ -8 dBFS: suave, sem pico alto
# O assobio é uma senoide contínua (1,5–1,95 kHz), então com o mesmo pico fica ~9 dB acima dos outros em RMS.
PEAK_BY_SOUND = {
    "assobio": 0.14,  # RMS ~ -22,5 dBFS, próximo aos demais sons
}
MAX_SECONDS = 0.45  # cabe numa batida a 120 BPM (0,5 s) sem invadir a seguinte
FADE = 0.008        # 8 ms de entrada e saída, sem estalo


def n_samples(seconds):
    return int(seconds * RATE)


def drop():
    # gota: "plop" curto (tom que sobe muito rápido e some) seguido de uma gotinha menor
    out = [0.0] * n_samples(0.22)
    for start, f0, f1, level in ((0.0, 650, 1900, 1.0), (0.075, 900, 2300, 0.3)):
        phase = 0.0
        for i in range(n_samples(0.14)):
            t = i / RATE
            freq = f0 + (f1 - f0) * (1 - math.exp(-t * 70))
            phase += 2 * math.pi * freq / RATE
            idx = n_samples(start) + i
            if idx < len(out):
                out[idx] += math.sin(phase) * math.exp(-t * 32) * level
    return out


def drum():
    # tambor: corpo médio (320 -> 170 Hz) com harmônicos e um estalo de ataque,
    # para soar também em alto-falante de notebook, que não reproduz graves
    rng = random.Random(3)
    out, phase = [], 0.0
    for i in range(n_samples(0.40)):
        t = i / RATE
        freq = 170 + 150 * math.exp(-t * 18)
        phase += 2 * math.pi * freq / RATE
        body = math.sin(phase) + 0.9 * math.sin(2 * phase) + 0.6 * math.sin(3 * phase)
        click = rng.uniform(-1, 1) * math.exp(-t * 220) * 0.8
        out.append(body * math.exp(-t * 10) + click)
    return out


def wood_block():
    # toc: duas parciais curtas e secas
    out = []
    for i in range(n_samples(0.15)):
        t = i / RATE
        s = math.sin(2 * math.pi * 820 * t) + 0.5 * math.sin(2 * math.pi * 1330 * t)
        out.append(s * math.exp(-t * 38))
    return out


def shaker():
    # chocalho: ruído em faixa média (cerca de 1 a 6 kHz), sem chiado agudo
    rng = random.Random(7)
    out, slow, fast = [], 0.0, 0.0
    for i in range(n_samples(0.28)):
        t = i / RATE
        noise = rng.uniform(-1, 1)
        fast += 0.45 * (noise - fast)
        slow += 0.04 * (noise - slow)
        band = fast - slow
        attack = min(1.0, t / 0.02)
        out.append(band * attack * math.exp(-t * 11))
    return out


def whistle():
    # assobio: tom agudo suave com deslize e leve vibrato
    out, phase = [], 0.0
    length = n_samples(0.42)
    for i in range(length):
        t = i / RATE
        freq = 1500 + 450 * (t / 0.42) + 18 * math.sin(2 * math.pi * 6 * t)
        phase += 2 * math.pi * freq / RATE
        env = math.sin(math.pi * min(1.0, t / 0.42)) ** 0.7
        out.append(math.sin(phase) * env)
    return out


SOUNDS = {
    "gota": drop,
    "tambor": drum,
    "toc": wood_block,
    "chocalho": shaker,
    "assobio": whistle,
}


def finish(samples, peak=PEAK):
    fade = n_samples(FADE)
    for i in range(min(fade, len(samples))):
        gain = i / fade
        samples[i] *= gain
        samples[-1 - i] *= gain
    top = max(abs(s) for s in samples) or 1.0
    return [s / top * peak for s in samples]


def write_wav(path, samples):
    with wave.open(str(path), "wb") as wav:
        wav.setnchannels(1)
        wav.setsampwidth(2)
        wav.setframerate(RATE)
        wav.writeframes(b"".join(struct.pack("<h", int(s * 32767)) for s in samples))


def main():
    folder = Path(sys.argv[1]) if len(sys.argv) > 1 else DEFAULT_OUT
    folder.mkdir(parents=True, exist_ok=True)
    for name, build in SOUNDS.items():
        peak = PEAK_BY_SOUND.get(name, PEAK)
        samples = finish(build(), peak=peak)
        assert len(samples) / RATE <= MAX_SECONDS, f"{name} passa de {MAX_SECONDS} s"
        write_wav(folder / f"{name}.wav", samples)
        print(f"{name}.wav  {len(samples) / RATE:.2f} s")


if __name__ == "__main__":
    main()
