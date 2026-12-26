"""PART 16 sounds, all synthesised here (own work). Run: python tools/gen_story_audio.py <output folder>"""
import numpy as np, wave, sys, os
from scipy.signal import butter, sosfilt
SR = 44100; R = np.random.default_rng(16); OUT = sys.argv[1]
T = lambda d: np.arange(int(d * SR)) / SR
def flt(x, f, kind): return sosfilt(butter(2, f, kind, fs=SR, output='sos'), x)
def save(name, x, peak=.85):
    x = x / np.abs(x).max() * peak; n = 200; x[:n] *= np.linspace(0, 1, n); x[-n:] *= np.linspace(1, 0, n)
    with wave.open(os.path.join(OUT, name + '.wav'), 'wb') as w: w.setparams((1, 2, SR, 0, 'NONE', '')); w.writeframes((x * 32767).astype('<i2').tobytes())
def bell(t, f, decay, parts=((1, 1), (2.76, .5), (5.4, .25), (8.9, .12))): return sum(a * np.sin(2 * np.pi * f * k * t) * np.exp(-t * decay * (1 + k * .25)) for k, a in parts)
# old phone: two bell cups struck 20 times a second, 1.4 s ring + pause
t = T(3.2); x = np.zeros(len(t))
for i in range(28):
    s = int(i * .05 * SR); h = T(.35); y = bell(h, 1180 if i % 2 else 1420, 9); x[s:s + len(h)] += y * .6
save('story_phone_ring', x)
# line: crackle, hum and a voice like shape without words
t = T(7); hum = .12 * np.sin(2 * np.pi * 50 * t) + .06 * np.sin(2 * np.pi * 150 * t); hiss = flt(R.standard_normal(len(t)), [500, 3000], 'band') * .12
cr = np.zeros(len(t)); cr[R.integers(0, len(t), 160)] = R.uniform(-1, 1, 160); cr = flt(cr, 1200, 'high') * 2.5
f0 = 112 + 14 * np.sin(2 * np.pi * .6 * t) + 7 * np.sin(2 * np.pi * 2.3 * t); buzz = 2 * ((np.cumsum(f0) / SR) % 1) - 1
syl = np.clip(np.sin(2 * np.pi * 3.7 * t + 1.5 * np.sin(2 * np.pi * .43 * t)), 0, 1) ** .6 * (np.sin(2 * np.pi * .31 * t + .4) > -.45)
voice = (flt(buzz, [380, 780], 'band') + .6 * flt(buzz, [1100, 1900], 'band')) * syl; save('story_phone_line', hum + hiss + cr + voice * .7, .5)
# tram bell: ding ding
t = T(1.6); x = bell(t, 1650, 4); y = np.zeros(len(t)); d = int(.28 * SR); y[d:] = x[:-d]; save('story_tram_bell', x + y, .7)
# power cut: falling hum, sub hit
t = T(4.2); f = 100 * np.exp(-t * .85) + 18; fall = np.sign(np.sin(2 * np.pi * np.cumsum(f) / SR)) * np.exp(-t * .8); hit = np.sin(2 * np.pi * np.cumsum(38 + 70 * np.exp(-t * 14)) / SR) * np.exp(-t * 1.6)
save('story_blackout', flt(fall, 700, 'low') * .5 + hit * 1.4 + flt(R.standard_normal(len(t)), 160, 'low') * np.exp(-t * 2.5) * 2, .95)
# generator loop: 2 s, whole periods
t = T(2); x = sum(a * np.sin(2 * np.pi * f * t + p) for f, a, p in ((25, .9, 0), (50, .7, 1), (75, .5, 2), (100, .35, .5), (200, .15, 1.2)))
k = np.fft.rfft(R.standard_normal(len(t))); fr = np.fft.rfftfreq(len(t), 1 / SR); k[(fr < 150) | (fr > 1800)] = 0; n = np.fft.irfft(k, len(t)); x = x * (1 + .3 * np.sin(2 * np.pi * 12.5 * t)) + n / np.abs(n).max() * .5
x = x / np.abs(x).max() * .6
with wave.open(os.path.join(OUT, 'story_generator_loop.wav'), 'wb') as w: w.setparams((1, 2, SR, 0, 'NONE', '')); w.writeframes((x * 32767).astype('<i2').tobytes())
# dragon: growl with moving formants, then breath
t = T(2.6); env = np.minimum(1, t * 5) * np.exp(-np.maximum(0, t - 1.1) * 2.2); f = 62 + 55 * np.sin(np.pi * np.clip(t / 1.5, 0, 1)) + 5 * R.standard_normal(len(t)).cumsum() / 900
s = 2 * ((np.cumsum(f) / SR) % 1) - 1; s2 = 2 * ((np.cumsum(f * 1.503) / SR) % 1) - 1; rough = 1 + .6 * np.sin(2 * np.pi * 27 * t); g = np.tanh((s + .6 * s2) * rough * 1.6)
save('story_dragon_roar', (flt(g, [90, 520], 'band') + .6 * flt(g, [800, 1500], 'band') + flt(R.standard_normal(len(t)), [300, 2600], 'band') * .35) * env, .95)
t = T(.6); env = np.sin(np.pi * np.clip(t / .42, 0, 1)) ** 2; save('story_wing', (flt(R.standard_normal(len(t)), [60, 420], 'band') + .3 * flt(R.standard_normal(len(t)), [600, 1800], 'band')) * env, .7)
t = T(1.5); save('story_ring', bell(t, 880, 3.2, ((1, 1), (2, .4), (3, .2))) + .7 * np.pad(bell(t, 1318.5, 3.2, ((1, 1), (2, .4))), (int(.07 * SR), 0))[:len(t)], .7)
