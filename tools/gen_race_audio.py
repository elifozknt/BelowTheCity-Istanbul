"""PART 17 sounds, all composed and synthesised here (own work): the dragon flight tune and the race engine.
Run: python tools/gen_race_audio.py <output folder>"""
import numpy as np, wave, sys, os
from scipy.signal import butter, sosfilt, lfilter
SR = 44100; R = np.random.default_rng(17); OUT = sys.argv[1]
def flt(x, f, kind): return sosfilt(butter(2, f, kind, fs=SR, output='sos'), x)
def save(name, x, peak=.85):
    x = x / np.abs(x).max() * peak
    with wave.open(os.path.join(OUT, name + '.wav'), 'wb') as w: w.setparams((x.shape[1] if x.ndim > 1 else 1, 2, SR, 0, 'NONE', '')); w.writeframes((x * 32767).astype('<i2').tobytes())
# ---------------------------------------------------------------- tune: 16 bars, 106 bpm, own melody
BPM = 106; Q = 60 / BPM; N = int(round(64 * Q * SR)); mix = np.zeros((N, 2)); wet = np.zeros(N)
def hz(n): return 440 * 2 ** ((n - 69) / 12)
def put(x, beat, vol, pan=0., rev=0.):
    i = (int(beat * Q * SR) + np.arange(len(x))) % N          # the tail wraps to the start: a seamless loop
    np.add.at(mix[:, 0], i, x * vol * (1 - max(0, pan))); np.add.at(mix[:, 1], i, x * vol * (1 + min(0, pan)))
    if rev: np.add.at(wet, i, x * vol * rev)
def pluck(n, d, bright=.6, decay=.996):                       # string: Karplus-Strong, double course like a saz
    L = int(d * SR); out = np.zeros(L)
    for det in (1, 1.004):
        P = SR / (hz(n) * det); k = int(P - 1); fr = P - 1 - k; e = np.zeros(L); b = R.uniform(-1, 1, k); e[:k] = flt(np.tile(b, 2), 900 + 5200 * bright, 'low')[k:]
        a = np.zeros(k + 4); a[0] = 1; a[k:k + 4] = -decay * np.convolve([.12, .76, .12], [1 - fr, fr]); out += lfilter([1], a, e)      # exact pitch
    out *= np.minimum(1, np.arange(L) / 60) * np.minimum(1, (L - np.arange(L)) / 1500); return out / (np.abs(out).max() + 1e-9)
def reed(n, d, vib=5.2):                                      # accordion like voice
    t = np.arange(int(d * SR)) / SR; f = hz(n) * (1 + .004 * np.sin(2 * np.pi * vib * t) * np.minimum(1, t * 3)); ph = np.cumsum(f) / SR
    x = sum((2 * ((ph * m + p) % 1) - 1) * a for m, a, p in ((1, 1, 0), (1.006, .8, .3), (.5, .35, .1))); x = flt(x, [220, 2600], 'band'); return x * np.minimum(1, t * 18) * np.minimum(1, (d - t) * 14) / 2.4
def bass(n, d): t = np.arange(int(d * SR)) / SR; p = 2 * np.pi * hz(n) * t; return np.tanh(1.6 * (np.sin(p) + .35 * np.sin(2 * p) + .12 * np.sin(3 * p))) * np.exp(-t * 2.2) * np.minimum(1, (d - t) * 40) * np.minimum(1, t * 200)
t = np.arange(int(.4 * SR)) / SR
dum = np.sin(2 * np.pi * np.cumsum(72 + 95 * np.exp(-t * 45)) / SR) * np.exp(-t * 11) + .15 * flt(R.standard_normal(len(t)), [300, 1500], 'band') * np.exp(-t * 70)
t = np.arange(int(.16 * SR)) / SR; tek = flt(R.standard_normal(len(t)), [1900, 6500], 'band') * np.exp(-t * 55) + .5 * np.sin(2 * np.pi * 980 * t) * np.exp(-t * 60); ka = tek * np.exp(-t * 25)
t = np.arange(int(.25 * SR)) / SR; clap = flt(R.standard_normal(len(t)), [900, 3800], 'band') * (sum(np.where(t > d, np.exp(-(t - d) * 130), 0) for d in (0, .011, .021)) * .6 + np.exp(-t * 24) * .6)
t = np.arange(int(.09 * SR)) / SR; zil = flt(R.standard_normal(len(t)), 7000, 'high') * np.exp(-t * 42)
CH = [('Gm', 43, (58, 62, 67)), ('Eb', 39, (58, 63, 67)), ('Bb', 46, (58, 62, 65)), ('F', 41, (57, 60, 65))]; CB = [('Cm', 36, (60, 63, 67)), ('Gm', 43, (58, 62, 67)), ('D', 38, (57, 62, 66)), ('Gm', 43, (58, 62, 67))]
form = CH + CH + CB + CH
# (beat in the 4 bar phrase, note, length)   A: skips upward, B: answers from above, the last A falls home
A1 = [(0, 67, .5), (.5, 70, .5), (1, 74, .75), (1.75, 72, .25), (2, 70, .5), (2.5, 72, .5), (3, 74, 1), (4, 75, .75), (4.75, 74, .25), (5, 72, .5), (5.5, 70, .5), (6, 67, 1.5), (8, 70, .5), (8.5, 74, .5), (9, 77, .75), (9.75, 75, .25), (10, 74, .5), (10.5, 72, .5), (11, 70, 1), (12, 69, .5), (12.5, 72, .5), (13, 77, .5), (13.5, 75, .5), (14, 72, 1.5)]
A2 = A1[:18] + [(12, 72, .5), (12.5, 70, .5), (13, 69, .5), (13.5, 65, .5), (14, 67, 1.75)]
B1 = [(0, 79, 1), (1, 75, .5), (1.5, 77, .5), (2, 75, .5), (2.5, 74, .5), (3, 72, 1), (4, 77, .5), (4.5, 74, .5), (5, 70, .5), (5.5, 74, .5), (6, 72, .5), (6.5, 70, .5), (7, 67, 1), (8, 66, .5), (8.5, 69, .5), (9, 72, .5), (9.5, 74, .5), (10, 75, .5), (10.5, 74, .5), (11, 72, .5), (11.5, 69, .5), (12, 70, .75), (12.75, 69, .25), (13, 67, 1), (14, 62, .5), (14.5, 66, .5), (15, 69, 1)]
for bar, (nm, root, tri) in enumerate(form):
    b0 = bar * 4
    for o, v in ((0, 1), (1.5, .75), (2, .95), (3.25, .5)): put(dum, b0 + o, .62 * v)
    for o, v in ((.5, .6), (1, .9), (2.5, .65), (3, .95), (3.5, .5)): put(tek, b0 + o, .34 * v, .25, .15)
    for o in np.arange(0, 4, .25):
        if R.random() < .55: put(ka, b0 + o + .02, .13 * R.uniform(.5, 1), .35)
        if o % .5 == .25 or o % 1 == .5: put(zil, b0 + o, .11 if o % 1 == .5 else .05, -.35)
    if bar >= 4:
        for o in (1, 3): put(clap, b0 + o, .30, -.1, .25)
    for o, n, d in ((0, root, .9), (1.5, root + 12, .45), (2, root + 7, .9), (3, root, .45), (3.5, root + 12, .4)): put(bass(n, d * Q), b0 + o, .42)
    for o in (.5, 1.5, 2.5, 3.5):
        for k, n in enumerate(tri): put(pluck(n + 12, .22, .8, .985), b0 + o + k * .012, .10, -.45 + k * .1, .2)
    if bar >= 4:
        for n in tri: put(reed(n, 3.9 * Q, 4.6), b0, .045, .3 - .1 * (n % 3), .5)
for ph, tune in enumerate((A1, A2, B1, A2)):
    for o, n, d in tune:
        put(pluck(n, d * Q + .35, .75), ph * 16 + o, .40, -.12, .3)
        if d >= .75: put(pluck(n + (1 if n in (69, 74, 62) else 2), .09, .6), ph * 16 + o - .08, .16, -.12)          # small grace note
        if d >= 1: [put(pluck(n, .22, .55), ph * 16 + o + k * .25, .17, -.05, .3) for k in range(1, int(d * 4))]          # tremolo on long notes
        if ph in (1, 2, 3): put(reed(n + (12 if ph == 3 else 0), d * Q * .95), ph * 16 + o, .11 if ph != 2 else .15, .2, .4)
w = np.concatenate([wet, wet]); rv = np.zeros((2 * N, 2))
for c, D in enumerate(((1557, 1617, 1491, 1422), (1580, 1640, 1514, 1445))):
    for d in D: a = np.zeros(d + 1); a[0] = 1; a[d] = -.78; rv[:, c] += lfilter([1], a, w)
mix += rv[N:] * .055; mix = np.stack([flt(np.tile(mix[:, c], 2), 35, 'high')[N:] for c in (0, 1)], 1); save('music_dragon', np.tanh(mix / np.abs(mix).max() * 1.5), .46)
# ---------------------------------------------------------------- race engine: high firing order, 1.5 s loop of whole periods
T = 1.5; n = int(T * SR); t = np.arange(n) / SR; f0 = 160; x = np.zeros(n)
for k, a in enumerate((.35, .5, 1, .55, .5, .85, .3, .28, .45, .16, .14, .25, .1, .09, .14), 1): x += a * np.sin(2 * np.pi * f0 / 2 * k * t + R.uniform(0, 6.28))
x = np.tanh(x * (1 + .12 * np.sin(2 * np.pi * 40 * t)) * .9); F = np.fft.rfft(R.standard_normal(n)); fr = np.fft.rfftfreq(n, 1 / SR); F[(fr < 900) | (fr > 5200)] = 0; nz = np.fft.irfft(F, n); save('f1_engine_loop', x + nz / np.abs(nz).max() * .22, .6)
