"""Procedural music, ambience and sound effects for Below The City.

Everything here is synthesised from scratch in this script (no samples), so it is original and released
by the project as CC0. Music and ambience are seamless loops encoded to OGG Vorbis (ffmpeg); short
effects are 16-bit WAV.

Run: python3 tools/gen_audio.py <Assets/_BelowTheCity/Audio>
"""
import os
import sys, subprocess, wave
import numpy as np
from scipy import signal

ROOT = next((a for a in sys.argv[1:] if not a.startswith("--")), "Assets/_BelowTheCity/Audio")
SR = 44100
MSR = 32000            # music / ambience sample rate (smaller files, still clean)
rng = np.random.default_rng(1923)
for d in ("Music", "Ambience", "SFX"):
    os.makedirs(os.path.join(ROOT, d), exist_ok=True)


# ------------------------------------------------------------------ helpers
def t_axis(dur, sr=SR): return np.arange(int(dur * sr)) / sr

def env_adsr(n, sr, a=0.005, d=0.1, s=0.6, r=0.2):
    a_n, d_n, r_n = int(a * sr), int(d * sr), int(r * sr)
    s_n = max(0, n - a_n - d_n - r_n)
    e = np.concatenate([np.linspace(0, 1, max(a_n, 1)), np.linspace(1, s, max(d_n, 1)), np.full(s_n, s), np.linspace(s, 0, max(r_n, 1))])
    return np.pad(e, (0, max(0, n - len(e))))[:n]

def env_exp(n, sr, decay): return np.exp(-np.arange(n) / sr / decay)

def lp(x, f, sr=SR, order=2):
    b, a = signal.butter(order, min(f / (sr / 2), 0.99), 'low'); return signal.lfilter(b, a, x)

def hp(x, f, sr=SR, order=2):
    b, a = signal.butter(order, min(f / (sr / 2), 0.99), 'high'); return signal.lfilter(b, a, x)

def bp(x, f0, f1, sr=SR, order=2):
    b, a = signal.butter(order, [f0 / (sr / 2), min(f1 / (sr / 2), 0.99)], 'band'); return signal.lfilter(b, a, x)

def noise(n): return rng.standard_normal(n)

def brown(n):
    x = np.cumsum(rng.standard_normal(n)); x = hp(x, 20); return x / (np.abs(x).max() + 1e-9)

def fit(x, n): return np.pad(x, (0, max(0, n - len(x))))[:n]

def norm(x, peak=0.9): return x * (peak / (np.abs(x).max() + 1e-9))

def midi(m): return 440.0 * 2 ** ((m - 69) / 12)

def reverb(x, sr, time=1.6, mix=0.25, seed=0):
    """Convolution with decaying noise (cheap plate)."""
    r = np.random.default_rng(seed)
    n = int(time * sr)
    ir = r.standard_normal(n) * np.exp(-np.arange(n) / sr / (time / 5))
    ir = lp(ir, 6000, sr)
    ir /= np.sqrt((ir ** 2).sum())
    wet = np.pad(signal.fftconvolve(x, ir), (0, 1))[:len(x) + n]
    out = np.pad(x, (0, n)) * (1 - mix) + wet * mix * 1.5
    return out

def loopify(x, n_loop):
    """Fold the tail (reverb) back onto the start so the loop is seamless."""
    out = x[:n_loop].copy()
    tail = x[n_loop:]
    out[:len(tail)] += tail[:n_loop]
    return out

def write_wav(path, x, sr=SR):
    x = np.clip(x, -1, 1)
    with wave.open(path, 'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(sr)
        w.writeframes((x * 32767).astype('<i2').tobytes())

def write_ogg(path, x, sr=MSR, quality=4):
    tmp = path[:-4] + '.tmp.wav'
    if x.ndim == 2:
        x = np.clip(x, -1, 1)
        with wave.open(tmp, 'wb') as w:
            w.setnchannels(2); w.setsampwidth(2); w.setframerate(sr)
            w.writeframes((x.T.reshape(-1) * 32767).astype('<i2').tobytes())
    else:
        write_wav(tmp, x, sr)
    subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', tmp, '-c:a', 'libvorbis', '-q:a', str(quality), path], check=True)
    os.remove(tmp)

def sfx(name, x, rms_db=-17.0):
    """Loudness-match effects (RMS target) without letting any peak exceed 0.9."""
    x = x - np.mean(x)
    rms = np.sqrt(np.mean(x ** 2)) + 1e-9
    gain = min(10 ** (rms_db / 20) / rms, 0.9 / (np.abs(x).max() + 1e-9))
    write_wav(os.path.join(ROOT, 'SFX', name + '.wav'), x * gain)

def periodic(f, dur): return max(1, round(f * dur)) / dur

def circular_lp(x, f, sr=SR):
    """Low-pass a loop without a seam: filter three copies and keep the middle one."""
    n = len(x); return lp(np.tile(x, 3), f, sr)[n:2 * n]


# ------------------------------------------------------------------ instruments
def pluck(freq, dur, sr, bright=0.5, decay=0.996):
    """Karplus-Strong plucked string (oud / saz flavour)."""
    n = int(dur * sr); period = max(2, int(sr / freq))
    buf = rng.uniform(-1, 1, period) * (0.5 + bright)
    out = np.zeros(n)
    for i in range(n):
        out[i] = buf[i % period]
        buf[i % period] = decay * 0.5 * (buf[i % period] + buf[(i + 1) % period])
    return lp(out, 2500 + 4000 * bright, sr)

def pad(freqs, dur, sr, detune=0.004, bright=1800):
    t = t_axis(dur, sr); x = np.zeros_like(t)
    for f in freqs:
        for d in (-detune, 0, detune):
            x += signal.sawtooth(2 * np.pi * f * (1 + d) * t + rng.uniform(0, 6))
    x = lp(x, bright, sr, 2)
    return x * env_adsr(len(t), sr, a=dur * 0.3, d=0.1, s=1.0, r=dur * 0.3) / (len(freqs) * 3)

def kick(sr, dur=0.35):
    t = t_axis(dur, sr); f = 45 + 90 * np.exp(-t * 30)
    return np.sin(2 * np.pi * np.cumsum(f) / sr) * env_exp(len(t), sr, 0.12)

def frame_drum(sr, low=True):
    """Darbuka-ish 'dum' (low) and 'tek' (high)."""
    dur = 0.4 if low else 0.12
    t = t_axis(dur, sr)
    if low:
        f = 90 + 60 * np.exp(-t * 25); body = np.sin(2 * np.pi * np.cumsum(f) / sr) * env_exp(len(t), sr, 0.15)
        return body + lp(noise(len(t)), 900, sr) * env_exp(len(t), sr, 0.02) * 0.3
    return bp(noise(len(t)), 1800, 6000, sr) * env_exp(len(t), sr, 0.025) + np.sin(2 * np.pi * 620 * t) * env_exp(len(t), sr, 0.03) * 0.4

def hat(sr): n = int(0.06 * sr); return hp(noise(n), 7000, sr) * env_exp(n, sr, 0.012)

def place(track, clip, at):
    i = int(at); j = min(len(track), i + len(clip))
    if i < len(track): track[i:j] += clip[:j - i]


# ------------------------------------------------------------------ music
def music_istanbul():
    """'Galata Sunset' — D hijaz, plucked melody over a warm pad and frame drum. 16 bars @ 84 bpm."""
    sr, bpm, bars = MSR, 84, 16
    beat = 60 / bpm; n = int(bars * 4 * beat * sr)
    track = np.zeros(n + sr * 4)
    hijaz = [62, 63, 66, 67, 69, 70, 72, 74]            # D Eb F# G A Bb C D
    chords = [[50, 57, 62], [48, 55, 60], [46, 53, 58], [45, 52, 57]]   # Dm-ish, C, Bb, A (hijaz cadence)
    for bar in range(bars):
        c = chords[(bar // 2) % 4]
        if bar % 2 == 0:
            place(track, pad([midi(m) for m in c], 2 * 4 * beat, sr) * 0.5, bar * 4 * beat * sr)
        # frame drum: dum . tek tek dum . tek .
        for k, low in ((0, True), (1.5, False), (2, False), (2.5, True), (3.5, False)):
            place(track, frame_drum(sr, low) * (0.45 if low else 0.22), (bar * 4 + k) * beat * sr)
    # melody: phrase of 8 bars repeated with variation
    phrase = [(0, 4, 1), (1, 5, 0.5), (1.5, 6, 0.5), (2, 5, 1), (3, 4, 1), (4, 3, 1.5), (5.5, 2, 0.5), (6, 1, 1), (7, 2, 1),
              (8, 4, 1), (9, 3, 0.5), (9.5, 2, 0.5), (10, 1, 1), (11, 0, 2), (13, 2, 1), (14, 1, 1), (15, 0, 1)]
    for rep in range(bars // 4):
        for beat_pos, deg, dur in phrase:
            m = hijaz[(deg + (2 if rep == 1 else 0)) % len(hijaz)]
            place(track, pluck(midi(m), dur * beat + 0.6, sr, 0.6) * 0.35, (rep * 16 + beat_pos) * beat * sr)
    # bass
    for bar in range(bars):
        root = chords[(bar // 2) % 4][0] - 12
        for k in (0, 2.5):
            t = t_axis(beat * 1.2, sr)
            place(track, np.sin(2 * np.pi * midi(root) * t) * env_exp(len(t), sr, 0.4) * 0.35, (bar * 4 + k) * beat * sr)
    out = reverb(track, sr, 2.2, 0.3, 1)
    return norm(loopify(out, n), 0.8)

def music_metro():
    """'Station Zero' — tense pulse in C minor, 100 bpm, 12 bars."""
    sr, bpm, bars = MSR, 100, 12
    beat = 60 / bpm; n = int(bars * 4 * beat * sr)
    track = np.zeros(n + sr * 3)
    t = t_axis(n / sr, sr)
    L = n / sr
    drone = (np.sin(2 * np.pi * periodic(midi(36), L) * t) + 0.5 * np.sin(2 * np.pi * periodic(midi(43) * 1.001, L) * t)) * 0.18
    drone *= 0.7 + 0.3 * np.sin(2 * np.pi * t / L * 2)
    track[:n] += drone
    for i in range(bars * 8):            # eighth-note bass pulse
        tt = t_axis(beat * 0.45, sr)
        f = midi(36 if (i // 8) % 4 != 3 else 35)
        place(track, lp(signal.square(2 * np.pi * f * tt), 500, sr) * env_exp(len(tt), sr, 0.12) * 0.22, i * beat / 2 * sr)
    for i in range(bars * 16):
        place(track, hat(sr) * (0.15 if i % 4 == 2 else 0.06), i * beat / 4 * sr)
    for bar in range(0, bars, 2):        # dissonant swells
        place(track, pad([midi(m) for m in (60, 63, 66)], 2 * 4 * beat, sr, 0.006, 1200) * 0.35, bar * 4 * beat * sr)
    for bar in range(bars):
        place(track, kick(sr) * 0.5, bar * 4 * beat * sr)
        place(track, kick(sr) * 0.35, (bar * 4 + 2.5) * beat * sr)
    return norm(loopify(reverb(track, sr, 1.8, 0.25, 2), n), 0.8)

def music_district():
    """'Machine City' — A minor pentatonic arpeggios, sub bass, shimmer. 110 bpm, 16 bars."""
    sr, bpm, bars = MSR, 110, 16
    beat = 60 / bpm; n = int(bars * 4 * beat * sr)
    track = np.zeros(n + sr * 3)
    prog = [[57, 60, 64, 67], [53, 57, 60, 64], [55, 59, 62, 67], [52, 55, 59, 64]]   # Am7 Fmaj7 G Em
    for bar in range(bars):
        ch = prog[(bar // 2) % 4]
        for s in range(16):
            m = ch[[0, 1, 2, 3, 2, 1, 3, 2][s % 8]] + (12 if s % 8 >= 4 else 0)
            tt = t_axis(beat / 4 * 0.9, sr)
            tone = (signal.square(2 * np.pi * midi(m) * tt, 0.3) * 0.5 + np.sin(2 * np.pi * midi(m) * tt))
            place(track, lp(tone, 3500, sr) * env_exp(len(tt), sr, 0.09) * 0.12, (bar * 4 + s / 4) * beat * sr)
        if bar % 2 == 0:
            place(track, pad([midi(m - 12) for m in ch[:3]], 2 * 4 * beat, sr, 0.005, 2400) * 0.4, bar * 4 * beat * sr)
        tt = t_axis(4 * beat, sr)
        place(track, np.sin(2 * np.pi * midi(ch[0] - 24) * tt) * env_adsr(len(tt), sr, 0.02, 0.3, 0.7, 0.3) * 0.3, bar * 4 * beat * sr)
        for k in range(4):
            place(track, kick(sr) * (0.45 if k % 2 == 0 else 0.2), (bar * 4 + k) * beat * sr)
            place(track, hat(sr) * 0.08, (bar * 4 + k + 0.5) * beat * sr)
    return norm(loopify(reverb(track, sr, 2.5, 0.3, 3), n), 0.8)

def music_finale():
    """'Wake the City' — bright D major, 92 bpm, 12 bars, plucks + pads + drums."""
    sr, bpm, bars = MSR, 92, 12
    beat = 60 / bpm; n = int(bars * 4 * beat * sr)
    track = np.zeros(n + sr * 4)
    prog = [[62, 66, 69], [59, 62, 66], [55, 59, 62], [57, 61, 64]]   # D Bm G A
    melody = [74, 76, 78, 81, 78, 76, 74, 73]
    for bar in range(bars):
        ch = prog[bar % 4]
        place(track, pad([midi(m) for m in ch] + [midi(ch[0] - 12)], 4 * beat, sr, 0.004, 3000) * 0.45, bar * 4 * beat * sr)
        for k in range(8):
            place(track, pluck(midi(ch[k % 3] + 12), beat * 0.6, sr, 0.8) * 0.18, (bar * 4 + k / 2) * beat * sr)
        place(track, pluck(midi(melody[bar % 8]), beat * 3, sr, 0.5) * 0.35, (bar * 4) * beat * sr)
        for k, low in ((0, True), (1, False), (2, True), (2.5, True), (3, False)):
            place(track, frame_drum(sr, low) * (0.4 if low else 0.25), (bar * 4 + k) * beat * sr)
    return norm(loopify(reverb(track, sr, 2.4, 0.3, 4), n), 0.8)


# ------------------------------------------------------------------ ambience (seamless loops)
def amb_city():
    sr, dur = MSR, 20.0; n = int(dur * sr)
    x = lp(brown(n + sr * 2), 400, sr) * 0.6 + lp(noise(n + sr * 2), 1500, sr) * 0.05
    for i in range(6):          # distant cars passing
        tt = t_axis(4.0, sr); f = 80 + 30 * np.sin(np.pi * tt / 4)
        car = lp(signal.sawtooth(2 * np.pi * np.cumsum(f) / sr), 600, sr) * np.sin(np.pi * tt / 4) ** 2 * 0.08
        place(x, car, rng.uniform(0, n))
    for i in range(3):          # far horn
        tt = t_axis(0.5, sr); place(x, (np.sin(2 * np.pi * 420 * tt) + np.sin(2 * np.pi * 520 * tt)) * env_adsr(len(tt), sr, 0.02, 0.05, 0.8, 0.1) * 0.03, rng.uniform(0, n))
    for i in range(5):          # gulls
        tt = t_axis(0.35, sr); f = 1800 - 900 * tt / 0.35 + 150 * np.sin(2 * np.pi * 18 * tt)
        place(x, np.sin(2 * np.pi * np.cumsum(f) / sr) * np.sin(np.pi * tt / 0.35) * 0.04, rng.uniform(0, n))
    return norm(loopify(x, n), 0.6)

def amb_sea():
    sr, dur = MSR, 16.0; n = int(dur * sr)
    t = t_axis(dur + 2, sr)
    swell = 0.5 + 0.5 * np.sin(2 * np.pi * t / 4.0) ** 3
    x = bp(noise(len(t)), 200, 2500, sr) * (0.15 + 0.85 * np.clip(swell, 0, 1)) * 0.5 + lp(brown(len(t)), 150, sr) * 0.3
    return norm(loopify(x, n), 0.6)

def amb_metro():
    sr, dur = MSR, 18.0; n = int(dur * sr)
    t = t_axis(dur + 2, sr)
    x = (np.sin(2 * np.pi * 50 * t) * 0.3 + np.sin(2 * np.pi * 100 * t) * 0.1) * (0.8 + 0.2 * np.sin(2 * np.pi * t / 6))  # 18 s = whole cycles
    x += lp(noise(len(t)), 300, sr) * 0.15
    for i in range(9):          # water drips
        tt = t_axis(0.25, sr); f = 1200 + 900 * np.exp(-tt * 40)
        place(x, np.sin(2 * np.pi * np.cumsum(f) / sr) * env_exp(len(tt), sr, 0.03) * 0.25, rng.uniform(0, n))
    return norm(loopify(reverb(x, sr, 2.8, 0.4, 5), n), 0.6)

def amb_district():
    sr, dur = MSR, 20.0; n = int(dur * sr)
    t = t_axis(dur + 2, sr)
    x = np.sin(2 * np.pi * 55 * t) * 0.25 + np.sin(2 * np.pi * 110.5 * t) * 0.1 + np.sin(2 * np.pi * 165 * t) * 0.05  # 20 s = whole cycles
    x += hp(noise(len(t)), 3000, sr) * 0.02 * (0.5 + 0.5 * np.sin(2 * np.pi * t / 5))
    for i in range(8):          # servo whirs
        tt = t_axis(0.8, sr); f = 300 + 500 * np.sin(np.pi * tt / 0.8)
        place(x, lp(signal.sawtooth(2 * np.pi * np.cumsum(f) / sr), 2000, sr) * np.sin(np.pi * tt / 0.8) * 0.05, rng.uniform(0, n))
    for i in range(10):         # electric ticks
        tt = t_axis(0.05, sr); place(x, hp(noise(len(tt)), 2000, sr) * env_exp(len(tt), sr, 0.006) * 0.3, rng.uniform(0, n))
    return norm(loopify(reverb(x, sr, 3.0, 0.35, 6), n), 0.6)


# ------------------------------------------------------------------ effects
def build_sfx():
    for i in range(4):          # footsteps on stone
        n = int(0.16 * SR)
        thump = np.sin(2 * np.pi * (70 + 20 * i) * t_axis(0.16)) * env_exp(n, SR, 0.03)
        scuff = bp(noise(n), 400 + 150 * i, 3000, SR) * env_exp(n, SR, 0.02)
        sfx(f"footstep_{i + 1}", thump * 0.8 + scuff)
    n = int(0.3 * SR); sfx("land", np.sin(2 * np.pi * 55 * t_axis(0.3)) * env_exp(n, SR, 0.06) + bp(noise(n), 200, 2500, SR) * env_exp(n, SR, 0.04))
    n = int(0.25 * SR); sfx("jump", bp(noise(n), 300, 1800, SR) * np.sin(np.pi * np.arange(n) / n) * 0.6)
    n = int(0.05 * SR); sfx("ui_click", np.sin(2 * np.pi * 1800 * t_axis(0.05)) * env_exp(n, SR, 0.008) + hp(noise(n), 4000, SR) * env_exp(n, SR, 0.003) * 0.3)
    n = int(0.04 * SR); sfx("ui_hover", np.sin(2 * np.pi * 2600 * t_axis(0.04)) * env_exp(n, SR, 0.01) * 0.5)
    tt = t_axis(0.45); sfx("notify", np.sin(2 * np.pi * 1318 * tt) * env_exp(len(tt), SR, 0.12) * (tt < 0.2) + np.sin(2 * np.pi * 1760 * tt) * env_exp(len(tt), SR, 0.15) * (tt >= 0.12))
    tt = t_axis(0.9)
    buzz = signal.square(2 * np.pi * 160 * tt) * ((tt % 0.3) < 0.18) * (tt < 0.55) * 0.25
    sfx("phone_message", lp(buzz, 900, SR) + np.sin(2 * np.pi * 1568 * tt) * env_exp(len(tt), SR, 0.2) * (tt > 0.55))
    tt = t_axis(0.2); sfx("pickup", np.sin(2 * np.pi * np.cumsum(500 + 900 * tt / 0.2) / SR) * env_exp(len(tt), SR, 0.08))
    n = int(0.35 * SR); sfx("throw", bp(noise(n), 500, 4000, SR) * np.sin(np.pi * np.arange(n) / n) ** 2)
    for i, base in enumerate((310, 410)):         # metal clang: inharmonic partials
        tt = t_axis(0.9); x = sum(np.sin(2 * np.pi * base * r * tt) * env_exp(len(tt), SR, 0.25 / r) for r in (1, 2.76, 5.4, 8.9))
        sfx(f"impact_{i + 1}", x + hp(noise(len(tt)), 2000, SR) * env_exp(len(tt), SR, 0.01))
    n = int(1.1 * SR); tt = t_axis(1.1)
    sfx("door_slide", bp(noise(n), 150, 1200, SR) * np.sin(np.pi * tt / 1.1) * 0.6 + np.sin(2 * np.pi * 60 * tt) * env_exp(n, SR, 0.1) * (tt > 0.95) * 0.8)
    tt = t_axis(0.6); ratchet = hp(noise(len(tt)), 2000, SR) * ((tt * 30) % 1 < 0.15) * (tt < 0.4) * 0.4
    sfx("lever", ratchet + np.sin(2 * np.pi * 80 * tt) * env_exp(len(tt), SR, 0.08) * (tt > 0.4))
    tt = t_axis(1.2); sfx("scan_pulse", np.sin(2 * np.pi * np.cumsum(400 + 1400 * tt / 1.2) / SR) * env_exp(len(tt), SR, 0.5) * 0.6 + np.sin(2 * np.pi * 2200 * tt) * env_exp(len(tt), SR, 0.05) * 0.3)
    tt = t_axis(0.5); sfx("sentinel_suspicious", (np.sin(2 * np.pi * 880 * tt) * (tt < 0.15) + np.sin(2 * np.pi * 1175 * tt) * (tt > 0.25) * (tt < 0.42)) * 0.7)
    tt = t_axis(1.0); f = np.where((tt * 4) % 1 < 0.5, 950, 700); sfx("sentinel_alert", signal.square(2 * np.pi * np.cumsum(f) / SR, 0.5) * 0.35 * env_adsr(len(tt), SR, 0.01, 0.1, 0.9, 0.2))
    tt = t_axis(0.8); sfx("capture", lp(signal.sawtooth(2 * np.pi * np.cumsum(1200 * np.exp(-tt * 5) + 60) / SR), 3000, SR) * env_exp(len(tt), SR, 0.3) + np.sin(2 * np.pi * 50 * tt) * env_exp(len(tt), SR, 0.25))
    tt = t_axis(0.6); chirp = np.sin(2 * np.pi * np.cumsum(1500 + 700 * np.sin(2 * np.pi * 9 * tt)) / SR) * ((tt * 6) % 1 < 0.7)
    sfx("mender_beep", chirp * env_adsr(len(tt), SR, 0.01, 0.1, 0.8, 0.1) * 0.6)
    n = int(2.0 * SR)
    pops = np.zeros(n)
    for _ in range(40):
        place(pops, hp(noise(int(0.02 * SR)), 2000, SR) * env_exp(int(0.02 * SR), SR, 0.003) * rng.uniform(0.3, 1), rng.uniform(0, n - 0.03 * SR))
    sfx("spark_loop", pops + hp(noise(n), 6000, SR) * 0.02, -24.0)
    tt = t_axis(1.6); sfx("node_repaired", sum(np.sin(2 * np.pi * midi(m) * tt) * env_exp(len(tt), SR, 0.6) * (tt > d) for m, d in ((74, 0), (78, 0.08), (81, 0.16), (86, 0.24))))
    tt = t_axis(5.0)
    boom = lp(noise(len(tt)), 160, SR) * env_exp(len(tt), SR, 0.9) * 2 + np.sin(2 * np.pi * np.cumsum(30 + 40 * np.exp(-tt)) / SR) * env_exp(len(tt), SR, 1.2)
    rise = sum(np.sin(2 * np.pi * midi(m) * tt) for m in (62, 69, 74, 78, 81)) * np.clip((tt - 0.5) / 3, 0, 1) * env_exp(len(tt), SR, 3) * 0.2
    sfx("core_awake", reverb(boom + rise, SR, 2.0, 0.35, 7)[:len(tt)])
    tt = t_axis(2.2)
    whistle = np.sin(2 * np.pi * np.cumsum(900 + 1200 * tt / 0.9) / SR) * (tt < 0.9) * 0.15
    bang = lp(noise(len(tt)), 1200, SR) * env_exp(len(tt), SR, 0.35) * (tt > 0.9) * 1.2
    crackle = np.zeros(len(tt))
    for _ in range(60): place(crackle, hp(noise(400), 3000, SR) * rng.uniform(0.1, 0.4), rng.uniform(1.0, 2.1) * SR)
    sfx("firework", reverb(whistle + bang + crackle, SR, 1.5, 0.3, 8)[:len(tt)])
    tt = t_axis(0.9); sfx("checkpoint", sum(np.sin(2 * np.pi * midi(m) * tt) * env_exp(len(tt), SR, 0.35) * (tt > d) for m, d in ((76, 0), (83, 0.1))))
    tt = t_axis(1.6); sfx("mission_complete", sum(fit(np.pad(pluck(midi(m), 1.6 - d, SR, 0.8), (int(d * SR), 0)), len(tt)) for m, d in ((69, 0), (73, 0.1), (76, 0.2), (81, 0.3))))
    tt = t_axis(2.5); sfx("game_over", sum(fit(np.pad(pluck(midi(m), 2.5 - d, SR, 0.3), (int(d * SR), 0)), len(tt)) for m, d in ((64, 0), (63, 0.35), (62, 0.7), (58, 1.05))) + np.sin(2 * np.pi * 41 * tt) * env_exp(len(tt), SR, 0.8) * 0.5)
    tt = t_axis(4.0); fan = pad([midi(m) for m in (62, 66, 69, 74)], 4.0, SR, 0.003, 4000)
    sfx("victory", fan + sum(fit(np.pad(pluck(midi(m), 4 - d, SR, 0.9), (int(d * SR), 0)), len(tt)) * 0.5 for m, d in ((74, 0), (78, 0.15), (81, 0.3), (86, 0.5))))
    tt = t_axis(0.7); sfx("horn", lp(signal.sawtooth(2 * np.pi * 415 * tt) + signal.sawtooth(2 * np.pi * 523 * tt), 2200, SR) * env_adsr(len(tt), SR, 0.01, 0.05, 0.9, 0.08))
    # engine loop: exactly 25 cycles of 50 Hz so it loops seamlessly; pitch is driven by VehicleEngineAudio
    tt = t_axis(0.4); f0 = 50          # 0.4 s = 20 cycles of 50 Hz and 10 of 25 Hz: seamless
    eng = sum(np.sin(2 * np.pi * f0 * k * tt + k) / k for k in range(1, 9)) + 0.3 * signal.square(2 * np.pi * f0 * 0.5 * tt)
    sfx("engine_loop", circular_lp(eng, 1600), -12.0)
    tt = t_axis(2.0); sfx("elevator_loop", np.sin(2 * np.pi * 75 * tt) * 0.5 + circular_lp(signal.sawtooth(2 * np.pi * 150 * tt), 600) * 0.2, -20.0)
    tt = t_axis(0.9); sfx("cell_insert", np.sin(2 * np.pi * 120 * tt) * env_exp(len(tt), SR, 0.05) + np.sin(2 * np.pi * np.cumsum(300 + 1500 * np.clip(tt / 0.8, 0, 1)) / SR) * (tt > 0.1) * env_exp(len(tt), SR, 0.6) * 0.4)
    tt = t_axis(1.5); sfx("barrier_down", np.sin(2 * np.pi * np.cumsum(900 * np.exp(-tt * 2) + 60) / SR) * env_exp(len(tt), SR, 0.7) + hp(noise(len(tt)), 1500, SR) * env_exp(len(tt), SR, 0.2) * 0.2)
    tt = t_axis(0.7); sfx("damage", lp(noise(len(tt)), 700, SR) * env_exp(len(tt), SR, 0.08) + np.sin(2 * np.pi * 90 * tt) * env_exp(len(tt), SR, 0.12))
    # PART 6: car crashes (heavy body thud + crunching sheet metal + ringing panels), light bumps, glass.
    def crunch(dur, count, lo, hi, spread):
        n = int(dur * SR); out = np.zeros(n)
        for _ in range(count):
            m = int(rng.uniform(0.01, 0.05) * SR)
            f0 = rng.uniform(lo, hi)
            burst = bp(noise(m), f0, min(f0 * 2.5, SR / 2 - 100), SR) * env_exp(m, SR, rng.uniform(0.004, 0.015))
            place(out, burst * rng.uniform(0.3, 1.0), rng.uniform(0, spread) ** 1.6 / spread ** 0.6 * SR)
        return out

    def glass(dur, count):
        n = int(dur * SR); out = np.zeros(n)
        for _ in range(count):
            m = int(0.12 * SR); tm = t_axis(0.12)
            ping = np.sin(2 * np.pi * rng.uniform(2800, 7500) * tm) * env_exp(m, SR, rng.uniform(0.01, 0.04))
            place(out, (ping + hp(noise(m), 5000, SR) * env_exp(m, SR, 0.006)) * rng.uniform(0.15, 0.6), rng.uniform(0.02, dur - 0.13) * SR)
        return out

    for i, (base, dur) in enumerate(((160, 1.4), (125, 1.6), (200, 1.3))):
        tt = t_axis(dur); n = len(tt)
        thud = lp(noise(n), 140, SR) * env_exp(n, SR, 0.09) * 3 + np.sin(2 * np.pi * np.cumsum(70 * np.exp(-tt * 6) + 38) / SR) * env_exp(n, SR, 0.16) * 1.4
        metal = sum(np.sin(2 * np.pi * base * r * tt + r) * env_exp(n, SR, 0.5 / r) for r in (1, 2.31, 3.93, 6.07)) * 0.35
        x = thud + crunch(dur, 45, 400, 3800, 0.35) * 1.3 + metal + glass(dur, 10 + 6 * i) * 0.6
        sfx(f"car_crash_{i + 1}", reverb(x, SR, 0.9, 0.18, 20 + i)[:n], -14.0)
    for i in range(2):
        tt = t_axis(0.5); n = len(tt)
        x = lp(noise(n), 220, SR) * env_exp(n, SR, 0.05) * 2 + crunch(0.5, 10, 600, 2500, 0.08) * 0.7 \
            + sum(np.sin(2 * np.pi * (260 + 60 * i) * r * tt) * env_exp(n, SR, 0.18 / r) for r in (1, 2.6, 4.4)) * 0.2
        sfx(f"car_bump_{i + 1}", x, -17.0)
    sfx("glass_break", glass(1.2, 40) + hp(noise(int(1.2 * SR)), 3000, SR) * env_exp(int(1.2 * SR), SR, 0.05) * 0.4, -18.0)
    tt = t_axis(1.0); n = len(tt)
    sfx("car_scrape", bp(noise(n), 900, 4200, SR) * (0.6 + 0.4 * np.sin(2 * np.pi * 13 * tt)) * np.sin(np.pi * tt / 1.0) ** 0.5, -20.0)


def build_sfx_part8():
    """PART 8: gunfight and side-job sounds (own RNG so the older effects stay byte-identical)."""
    r8 = np.random.default_rng(808)
    nz = lambda n: r8.standard_normal(n)
    for i, (body, crack, tail, name) in enumerate(((95, 0.004, 0.28, "gunshot_1"), (82, 0.005, 0.32, "gunshot_2"))):
        tt = t_axis(0.9); n = len(tt)
        snap = hp(nz(n), 1500, SR) * env_exp(n, SR, crack) * 3.0
        boom = lp(nz(n), 900, SR) * env_exp(n, SR, 0.035) * 2.2 + np.sin(2 * np.pi * np.cumsum(body * np.exp(-tt * 18) + 45) / SR) * env_exp(n, SR, 0.07) * 1.6
        x = reverb(snap + boom, SR, 1.2, 0.22, 80 + i)[:n] * env_exp(n, SR, tail)
        sfx(name, x, -12.0)
    for i in range(2):          # enemy guns: a bit darker and further away
        tt = t_axis(0.9); n = len(tt)
        x = lp(hp(nz(n), 300, SR) * env_exp(n, SR, 0.01) * 2 + lp(nz(n), 600, SR) * env_exp(n, SR, 0.05) * 2, 3500 - 600 * i, SR)
        sfx(f"gunshot_enemy_{i + 1}", reverb(x, SR, 1.5, 0.35, 90 + i)[:n], -15.0)
    def click(at, n, f, amp):
        out = np.zeros(n); m = int(0.025 * SR)
        c = (np.sin(2 * np.pi * f * t_axis(0.025)) + hp(nz(m), 3000, SR) * 0.6) * env_exp(m, SR, 0.004) * amp
        place(out, c, int(at * SR)); return out
    n = int(1.3 * SR)
    sfx("reload", click(0.05, n, 1400, 1) + click(0.12, n, 900, 0.6) + bp(nz(n), 600, 3000, SR) * env_exp(n, SR, 0.08) * 0.15
        + click(0.85, n, 1700, 1.2) + click(1.0, n, 2200, 1.1), -19.0)
    n = int(0.12 * SR); sfx("empty_click", click(0.0, n, 2500, 1) + click(0.03, n, 1200, 0.4), -22.0)
    for i in range(2):
        n = int(0.35 * SR)
        x = bp(nz(n), 1200 + 800 * i, 7000, SR) * env_exp(n, SR, 0.02) + np.sin(2 * np.pi * (1800 + 700 * i) * t_axis(0.35)) * env_exp(n, SR, 0.05) * 0.3
        sfx(f"bullet_impact_{i + 1}", x, -20.0)
    tt = t_axis(0.09); sfx("hit_marker", np.sin(2 * np.pi * 2400 * tt) * env_exp(len(tt), SR, 0.03) + np.sin(2 * np.pi * 3600 * tt) * env_exp(len(tt), SR, 0.02) * 0.5, -20.0)
    tt = t_axis(0.45); n = len(tt)
    sfx("bullet_whiz", bp(nz(n), 1500, 6000, SR) * np.exp(-((tt - 0.12) / 0.06) ** 2) * (1 + 0.5 * np.sin(2 * np.pi * 60 * tt)), -22.0)
    tt = t_axis(0.9)
    sfx("job_start", sum(np.sin(2 * np.pi * midi(m) * tt) * env_exp(len(tt), SR, 0.25) * (tt >= k * 0.11) for k, m in enumerate((69, 74, 78))) * 0.5, -18.0)
    tt = t_axis(1.6)
    sfx("job_complete", reverb(sum(np.sin(2 * np.pi * midi(m) * tt) * env_exp(len(tt), SR, 0.5) * (tt >= k * 0.12) for k, m in enumerate((72, 76, 79, 84))) * 0.5, SR, 1.4, 0.25, 95)[:len(tt)], -16.0)
    tt = t_axis(1.1)
    sfx("job_fail", sum(np.sin(2 * np.pi * midi(m) * tt) * env_exp(len(tt), SR, 0.35) * (tt >= k * 0.2) for k, m in enumerate((67, 63, 58))) * 0.5, -18.0)


def build_sfx_part9():
    """PART 9: explosions and the slow-motion whoosh (own RNG)."""
    r9 = np.random.default_rng(909)
    nz = lambda n: r9.standard_normal(n)
    for i, (low, dur) in enumerate(((42, 3.2), (36, 3.6))):
        tt = t_axis(dur); n = len(tt)
        crack = hp(nz(n), 900, SR) * env_exp(n, SR, 0.012) * 2.5
        body = lp(nz(n), 420, SR) * env_exp(n, SR, 0.35) * 3.0
        sub = np.sin(2 * np.pi * np.cumsum(low + 60 * np.exp(-tt * 9)) / SR) * env_exp(n, SR, 0.5) * 2.2
        debris = np.zeros(n)
        for _ in range(40):
            m = int(r9.uniform(0.01, 0.05) * SR)
            place(debris, bp(nz(m), 1500, 6000, SR) * env_exp(m, SR, 0.01) * r9.uniform(0.1, 0.5), int(r9.uniform(0.15, dur - 0.1) * SR))
        rumble = lp(nz(n), 160, SR) * np.minimum(1, tt / 0.1) * env_exp(n, SR, 1.1) * 1.5
        x = reverb(crack + body + sub + debris * 0.6 + rumble, SR, 2.2, 0.3, 120 + i)[:n]
        sfx(f"explosion_{i + 1}", x, -11.0)
    tt = t_axis(1.2); n = len(tt)
    sweep = np.sin(2 * np.pi * np.cumsum(900 * np.exp(-tt * 2.5) + 80) / SR) * 0.25
    air = bp(nz(n), 300, 2500, SR) * np.sin(np.pi * tt / 1.2) ** 2
    sfx("slowmo_whoosh", reverb(sweep * env_exp(n, SR, 0.5) + air, SR, 1.8, 0.4, 130)[:n], -20.0)


def build_sfx_part10():
    """PART 10: crate opening + reel tick (own RNG)."""
    r10 = np.random.default_rng(1010)
    nz = lambda n: r10.standard_normal(n)
    tt = t_axis(1.2); n = len(tt)
    clunk = lp(nz(n), 900, SR) * env_exp(n, SR, 0.05) * 2
    creak = np.sin(2 * np.pi * np.cumsum(180 + 120 * np.sin(2 * np.pi * 3 * tt)) / SR) * env_exp(n, SR, 0.25) * 0.3 * (tt > 0.05)
    shimmer = sum(np.sin(2 * np.pi * midi(m) * tt) * env_exp(n, SR, 0.5) * (tt >= 0.15 + k * 0.07) for k, m in enumerate((84, 88, 91, 96))) * 0.18
    sfx("crate_open", reverb(clunk + creak + shimmer, SR, 1.4, 0.25, 140)[:n], -15.0)
    tt = t_axis(0.05); n = len(tt)
    sfx("reel_tick", (np.sin(2 * np.pi * 1900 * tt) + hp(nz(n), 3000, SR) * 0.4) * env_exp(n, SR, 0.006), -20.0)


def main():
    if "--part8" in sys.argv:
        build_sfx_part8(); print("PART 8 sfx done"); return
    if "--part10" in sys.argv:
        build_sfx_part10(); print("PART 10 sfx done"); return
    if "--part9" in sys.argv:
        build_sfx_part9(); print("PART 9 sfx done"); return
    for name, fn in (("music_istanbul", music_istanbul), ("music_metro", music_metro), ("music_district", music_district), ("music_finale", music_finale)):
        x = fn(); write_ogg(os.path.join(ROOT, "Music", name + ".ogg"), x, MSR, 5); print(name, round(len(x) / MSR, 1), "s")
    for name, fn in (("amb_city", amb_city), ("amb_sea", amb_sea), ("amb_metro", amb_metro), ("amb_district", amb_district)):
        x = fn(); write_ogg(os.path.join(ROOT, "Ambience", name + ".ogg"), x, MSR, 3); print(name, round(len(x) / MSR, 1), "s")
    build_sfx()
    build_sfx_part8()
    build_sfx_part9()
    build_sfx_part10()
    print("sfx:", sorted(os.listdir(os.path.join(ROOT, "SFX"))))


main()
