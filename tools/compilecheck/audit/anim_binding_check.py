# Verifies that Rocketbox animation clips drive the Rocketbox avatar correctly under Unity Generic-rig rules
# (bones bound by name, node-local transforms from the clip). Input: assimp JSON exports (assimp export X.fbx X.json -fjson).
# Output: point-splat renders of bind / animated poses.
# Emulates Unity Generic-rig playback: anim file's node-local transforms (keys) drive same-named bones; mesh skinned with the avatar's bind matrices.
import json, sys, numpy as np
from PIL import Image
from scipy.spatial.transform import Rotation as R

av=json.load(open('/tmp/avatar.json'))
def nodes_of(d):
    out={}
    def walk(n,parent):
        out[n['name']]=(parent,np.array(n['transformation']).reshape(4,4))
        for c in n.get('children',[]): walk(c,n['name'])
    walk(d['rootnode'],None); return out
AV=nodes_of(av)

def world(nodes, local):
    W={}
    def get(n):
        if n in W: return W[n]
        p,_=nodes[n]; M=local[n]
        W[n]=M if p is None else get(p)@M
        return W[n]
    for n in nodes: get(n)
    return W

def pose_from_anim(path, frac):
    if path is None:
        return world(AV,{k:v[1] for k,v in AV.items()})
    an=json.load(open(path)); N=nodes_of(an)
    local={k:v[1].copy() for k,v in N.items()}
    A=an['animations'][0]; t=A['duration']*frac
    def key(keys):
        best=min(keys,key=lambda k:abs(k[0]-t)); return best[1]
    for ch in A['channels']:
        n=ch['name']
        if n not in local: continue
        T=np.eye(4)
        p=key(ch['positionkeys']) if ch.get('positionkeys') else local[n][:3,3]
        q=key(ch['rotationkeys']) if ch.get('rotationkeys') else None   # assimp: w,x,y,z
        s=key(ch['scalingkeys']) if ch.get('scalingkeys') else [1,1,1]
        Rm=R.from_quat([q[1],q[2],q[3],q[0]]).as_matrix() if q is not None else local[n][:3,:3]/np.linalg.norm(local[n][:3,:3],axis=0)
        T[:3,:3]=Rm*np.array(s); T[:3,3]=p
        local[n]=T
        # assimp folds the FBX pivot helpers (X_$AssimpFbx$_Translation/PreRotation/Rotation) into the channel of X
        for h in local:
            if h.startswith(n + '_$AssimpFbx$_'): local[h]=np.eye(4)
    # Unity's generic binding drives avatar bones by name: use anim world for names present, keep the avatar elsewhere
    Wa=world(N,local)
    return Wa

def render(path, frac, out):
    W=pose_from_anim(path,frac)
    tex=np.asarray(Image.open('/tmp/courier_tex/Courier_Body_Albedo.jpg').convert('RGB'))
    pts=[];cols=[]
    for mi,m in enumerate(av['meshes'][:2]):
        v=np.array(m['vertices']).reshape(-1,3); vv=np.zeros_like(v); wsum=np.zeros(len(v))
        for b in m['bones']:
            if b['name'] not in W: continue
            off=np.array(b['offsetmatrix']).reshape(4,4); M=W[b['name']]@off
            for idx,w in b['weights']:
                vv[idx]+=w*(M[:3,:3]@v[idx]+M[:3,3]); wsum[idx]+=w
        ok=wsum>0.5; vv=vv[ok]
        uv=np.array(m['texturecoords'][0]).reshape(-1,2)[ok] if m.get('texturecoords') else None
        pts.append(vv)
        if mi==0 and uv is not None:
            px=(np.clip(uv[:,0],0,1)*2047).astype(int); py=((1-np.clip(uv[:,1],0,1))*2047).astype(int); cols.append(tex[py,px])
        else: cols.append(np.tile([170,120,90],(len(vv),1)))
    P=np.vstack(pts); C=np.vstack(cols)
    img=np.full((520,360,3),40,np.uint8); z=np.full((520,360),1e9)
    x=P[:,0]; y=P[:,1]; d=P[:,2]
    cx=(x-x.mean()); s=480/ (y.max()-y.min()+1e-6)
    X=(180+cx*s).astype(int); Y=(500-(y-y.min())*s).astype(int)
    for i in np.argsort(-d):
        for dx in (0,1):
            for dy in (0,1):
                xx,yy=X[i]+dx,Y[i]+dy
                if 0<=xx<360 and 0<=yy<520: img[yy,xx]=C[i]
    Image.fromarray(img).save(out)
    return P

render(None,0,'/tmp/render/u_bind.png')
for a in sys.argv[1:]:
    render(f'/tmp/{a}.json',0.3,f'/tmp/render/u_{a}.png')
