import numpy as np, cv2, sys
exec(open('/tmp/hoca/proto.py').read().split("def jacket_torso")[0])
v,n,uv,f,W=mesh('AvatarHead')
img=cv2.imread(TEX+'AvatarHeadMale_Color_1K.jpg')[:,:,::-1].astype(np.float32)
S=img.shape[0]
P=np.zeros((S,S,3),np.float32); N=np.zeros((S,S,3),np.float32); cov=np.zeros((S,S),np.uint8)
px=np.stack([uv[:,0]%1*S, (1-uv[:,1]%1)*S],1)
for t in f:
    a,b,c=px[t]
    if abs(a[0]-b[0])>S/2 or abs(a[0]-c[0])>S/2: continue
    x0,y0=np.floor(np.minimum(np.minimum(a,b),c)).astype(int); x1,y1=np.ceil(np.maximum(np.maximum(a,b),c)).astype(int)
    x0=max(x0,0);y0=max(y0,0);x1=min(x1,S-1);y1=min(y1,S-1)
    ys,xs=np.mgrid[y0:y1+1,x0:x1+1]; q=np.stack([xs+.5,ys+.5],-1)
    d=(b[1]-c[1])*(a[0]-c[0])+(c[0]-b[0])*(a[1]-c[1])
    if abs(d)<1e-9: continue
    l1=((b[1]-c[1])*(q[...,0]-c[0])+(c[0]-b[0])*(q[...,1]-c[1]))/d
    l2=((c[1]-a[1])*(q[...,0]-c[0])+(a[0]-c[0])*(q[...,1]-c[1]))/d
    l3=1-l1-l2
    m=(l1>-0.02)&(l2>-0.02)&(l3>-0.02)
    L=np.stack([l1,l2,l3],-1)[m]
    P[ys[m],xs[m]]=L@v[t]; N[ys[m],xs[m]]=L@n[t]; cov[ys[m],xs[m]]=1
# fill uncovered texels from neighbours (seam padding)
for _ in range(12):
    k=np.ones((3,3),np.float32)
    w=cv2.filter2D(cov.astype(np.float32),-1,k)
    for A in (P,N):
        s=cv2.filter2D(A*cov[...,None],-1,k)
        hole=(cov==0)&(w>0)
        A[hole]=s[hole]/w[hole][:,None]
    cov=np.where(w>0,1,cov).astype(np.uint8)
np.save("/tmp/hoca/P.npy",P)
x,y,z=P[...,0],P[...,1],P[...,2]; ax=np.abs(x)
def ss(e0,e1,t): u=np.clip((t-e0)/(e1-e0),0,1); return u*u*(3-2*u)
rng=np.random.default_rng(7)
def strands(scale,seed):
    r=np.random.default_rng(seed).normal(0,1,(S,S)).astype(np.float32)
    r=cv2.GaussianBlur(r,(0,0),scale); return r/r.std()
noise=strands(1.2,1)*0.6+strands(4,2)*0.4
luma=img@np.array([0.299,0.587,0.114],np.float32)
# ---- nape / back of head: real hair down to a natural hairline
behind=ss(-0.005,-0.035,z)                  # behind the ears
hairline=1.616+0.012*ss(0.02,0.06,ax)+0.0015*strands(2,9)         # slightly higher toward the sides
nape=behind*ss(hairline-0.004,hairline+0.010,y)*(1-ss(1.70,1.72,y)*0)  
hair_col=np.array([19,16,14],np.float32)[None,None,:]*(1+0.3*noise[...,None])
hair_alpha=nape*np.clip((luma-30)/40,0,1)    # only darken where it is not hair yet
# ---- beard: full, dark, well-kept; clean neck under it
front=ss(-0.005,0.02,z)
upper=1.646-0.006*ss(0.02,0.05,ax)+0.035*ss(0.062,0.08,ax)          # cheek line rises... falls toward the jaw corners
beard_zone=front*(1-ss(upper-0.006,upper+0.006,y))
jaw=1.552+0.045*ss(0.06,0.0,z)
beard_zone*=ss(jaw-0.008,jaw+0.008,y)
mouth=ss(0.030,0.022,ax)*ss(1.609,1.614,y)*(1-ss(1.631,1.635,y))*ss(0.098,0.106,z)
nostril=ss(0.026,0.018,ax)*ss(1.643,1.649,y)
beard_zone*=(1-mouth)*(1-nostril)*(1-ss(0.08,0.095,ax))
beard_col=(0.5*np.array([30,24,20],np.float32)[None,None,:]+0.5*img*0.35)*(1+0.18*noise[...,None])
beard_alpha=beard_zone*0.88
# neck below the beard: plain skin, no grey smear
skin=np.median(img[(y<1.535)&(y>1.50)&(z>0.0)&(luma>120)].reshape(-1,3),0)
neck=front*(1-ss(jaw-0.012,jaw-0.002,y))*ss(1.48,1.50,y)
skin_col=skin[None,None,:]*(1+0.03*strands(6,3)[...,None])
out=img.copy()
neckback=behind*(1-ss(hairline-0.022,hairline-0.008,y))*ss(1.48,1.50,y)
neck=np.maximum(neck,neckback*0.85)
out=out*(1-neck[...,None])+skin_col*neck[...,None]
out=out*(1-beard_alpha[...,None])+beard_col*beard_alpha[...,None]
out=out*(1-hair_alpha[...,None])+hair_col*hair_alpha[...,None]
print('skin',skin)
import os
if os.environ.get('DBG'):
    out=img*0.5; out[...,0]+=255*hair_alpha*0.5; out[...,1]+=255*beard_alpha*0.5
cv2.imwrite(sys.argv[1],np.clip(out,0,255).astype(np.uint8)[:,:,::-1],[cv2.IMWRITE_JPEG_QUALITY,95])
