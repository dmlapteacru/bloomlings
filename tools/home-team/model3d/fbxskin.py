"""Reads an FBX's nodes, clips and skin clusters directly and skins its meshes at any time of a clip.

Blender's own importer drops the bones' default scales of a clip-only file (the open hand and the fist swap by scale), which
tears the arms; here each bone's world matrix is worked out from its local translation, rotation and scale, as a game engine
does. Used by render.py inside Blender's Python (its FBX parser).
"""
import math

import numpy as np
from io_scene_fbx import parse_fbx

KT=46186158000.0
def euler(r):
    x,y,z=np.radians(r); cx,sx,cy,sy,cz,sz=math.cos(x),math.sin(x),math.cos(y),math.sin(y),math.cos(z),math.sin(z)
    X=np.array([[1,0,0],[0,cx,-sx],[0,sx,cx]]);Y=np.array([[cy,0,sy],[0,1,0],[-sy,0,cy]]);Z=np.array([[cz,-sz,0],[sz,cz,0],[0,0,1]])
    return Z@Y@X
def trs(t,r,s):
    m=np.eye(4); m[:3,:3]=euler(r)@np.diag(s); m[:3,3]=t; return m
class Fbx:
    def __init__(s,path):
        root,_=parse_fbx.parse(path)
        sec={e.id:e for e in root.elems if e}
        s.obj={}; s.name={}
        for e in sec[b'Objects'].elems:
            s.obj[e.props[0]]=e; s.name[e.props[0]]=e.props[1].split(b'\x00')[0].decode()
        s.con=[(c.props[1],c.props[2],c.props[3] if len(c.props)>3 else None) for c in sec[b'Connections'].elems]
        s.kids={}; s.par={}
        for a,b,p in s.con: s.kids.setdefault(b,[]).append((a,p)); s.par.setdefault(a,[]).append((b,p))
        s.model={i:e for i,e in s.obj.items() if e.id==b'Model'}
        s.id={s.name[i]:i for i in s.model}
        s.lcl={i:s._lcl(e) for i,e in s.model.items()}
        s.mp={i:next((b for b,p in s.par.get(i,[]) if b in s.model),None) for i in s.model}
    def sub(s,e,k): return next((x for x in e.elems if x.id==k),None)
    def _lcl(s,e):
        d={b'Lcl Translation':(0,0,0),b'Lcl Rotation':(0,0,0),b'Lcl Scaling':(1,1,1)}
        for p in s.sub(e,b'Properties70').elems:
            if p.props[0] in d: d[p.props[0]]=tuple(p.props[4:7])
            if p.props[0] in (b'PreRotation',b'PostRotation',b'RotationPivot',b'ScalingPivot') and any(abs(x)>1e-6 for x in p.props[4:7]): print('PIVOT',s.name[e.props[0]],p.props)
        return [np.array(d[k],float) for k in (b'Lcl Translation',b'Lcl Rotation',b'Lcl Scaling')]
    def world(s,lcl):
        W={}
        def w(i):
            if i not in W:
                m=trs(*lcl[i]); W[i]=m if s.mp[i] is None else w(s.mp[i])@m
            return W[i]
        for i in s.model: w(i)
        return {s.name[i]:m for i,m in W.items()}
    def clips(s):
        out={}
        for i,e in s.obj.items():
            if e.id!=b'AnimationStack': continue
            cur={}
            for l,_ in s.kids[i]:
                for n,_ in s.kids[l]:
                    if s.obj[n].id!=b'AnimationCurveNode': continue
                    for m,p in s.par[n]:
                        if m in s.model:
                            k={b'Lcl Translation':0,b'Lcl Rotation':1,b'Lcl Scaling':2}.get(p)
                            if k is None: continue
                            for c,ax in s.kids.get(n,[]):
                                ce=s.obj[c]; t=np.array(s.sub(ce,b'KeyTime').props[0],float)/KT; v=np.array(s.sub(ce,b'KeyValueFloat').props[0],float)
                                cur[(m,k,{b'd|X':0,b'd|Y':1,b'd|Z':2}[ax])]=(t,v)
            out[s.name[i].split('_')[-1]]=cur
        return out
    def pose(s,cur,t):
        l={i:[x.copy() for x in v] for i,v in s.lcl.items()}
        for (m,k,a),(ts,vs) in cur.items():
            if k==1: vs=np.unwrap(vs,period=360)
            l[m][k][a]=np.interp(t,ts,vs)
        return s.world(l)
    def meshes(s):
        out={}
        for g,e in s.obj.items():
            if e.id!=b'Geometry': continue
            v=np.array(s.sub(e,b'Vertices').props[0],float).reshape(-1,3)
            mdl=next(b for b,p in s.par[g] if b in s.model)
            cl=[]
            for d,_ in s.kids[g]:
                if s.obj[d].id==b'Deformer':
                    for c,_ in s.kids[d]:
                        ce=s.obj[c]; ix=s.sub(ce,b'Indexes')
                        if ix is None: continue
                        bone=next(s.name[a] for a,_ in s.kids[c] if a in s.model)
                        cl.append((bone,np.array(ix.props[0]),np.array(s.sub(ce,b'Weights').props[0]),np.array(s.sub(ce,b'Transform').props[0]).reshape(4,4).T,np.array(s.sub(ce,b'TransformLink').props[0]).reshape(4,4).T))
            out[s.name[mdl]]=dict(v=v,mesh=s.world(s.lcl)[s.name[mdl]],cl=cl)
        return out
def skin(m,W=None):
    h=np.c_[m['v'],np.ones(len(m['v']))]; out=np.zeros((len(h),3)); tot=np.zeros(len(h))
    for b,ix,w,T,L in m['cl']:
        M=(L if W is None else W[b])@np.linalg.inv(L)@m['mesh']
        out[ix]+=w[:,None]*(h[ix]@M.T)[:,:3]; tot[ix]+=w
    return out/np.maximum(tot,1e-9)[:,None], tot
