#!/usr/bin/env python3
"""The event pictures' own colours again (2026-12-22): apart enough to tell cubes from each other, but natural. tune.py alone pushed the large
scenes' colours to the edge of the screen's range (a willow turned yellow). Here every colour stays as near its original as it can: it moves
mostly in lightness, its saturation grows little, its hue hardly turns; the pairs must be GOAL apart. Rewrites `pal` and `de` of events.json."""
import json,os,sys
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import numpy as np
from multiprocessing import Pool
from tune import de,rgb2lab
def lab2rgb(L):
    fy=(L[...,0]+16)/116;fx=fy+L[...,1]/500;fz=fy-L[...,2]/200;g=lambda t:np.where(t>.206893,t**3,(t-16/116)/7.787)
    x=np.stack([g(fx)*.9505,g(fy),g(fz)*1.089],-1);M=np.linalg.inv(np.array([[.4124,.3576,.1805],[.2126,.7152,.0722],[.0193,.1192,.9505]]));r=x@M.T
    return np.where(r<=.0031308,12.92*r,1.055*np.sign(r)*np.abs(r)**(1/2.4)-.055)
def one(a):
    k,rows,p,goal=a;cs=sorted(set(''.join(rows))-set('.#~'));O=rgb2lab(np.array([[int(p[c][i:i+2],16) for i in(1,3,5)] for c in cs])/255.);n=len(cs)
    cnt=np.array([''.join(rows).count(c) for c in cs],float);w=.6+(cnt/cnt.sum()*n)**.5;C0=np.hypot(O[:,1],O[:,2]);h0=np.arctan2(O[:,2],O[:,1]);best=None
    def cost(i,x):   # how far from the original: lightness cheap, saturation past the original dear, hue dear
        C=np.hypot(x[1],x[2]);dh=(np.arctan2(x[2],x[1])-h0[i]+np.pi)%(2*np.pi)-np.pi;up=max(0,C-C0[i])
        return w[i]*(((x[0]-O[i,0])/7)**2+(min(0,C-C0[i])/8)**2+(up/5)**2+(up>14)*4+(dh*min(C0[i],45)/6)**2)
    for seed in range(3):
        g=np.random.default_rng(seed);X=O.copy();D=de(X[:,None],X[None]);D[np.arange(n),np.arange(n)]=99;pen=lambda d:np.where(d<goal,(goal-d)**2*.9+3*(goal-d),0)
        co=np.zeros(n);P=pen(D);T0=6.;IT=14000
        for it in range(IT):
            T=T0*(.004**(it/IT));q=P.sum(1);i=int(g.choice(n,p=(q+.5)/(q+.5).sum())) if g.random()<.7 else int(g.integers(n));s=8*(1-it/IT)+.6
            x=X[i]+g.normal(0,1,3)*[s,s*.8,s*.8];r=lab2rgb(x)
            if r.min()<-.002 or r.max()>1.002 or not 6<x[0]<99: continue
            d=de(x[None],X);d[i]=99;pp=pen(d);c=cost(i,x);dl=c-co[i]+(pp-P[i]).sum()
            if dl<0 or g.random()<np.exp(-dl/T): X[i]=x;co[i]=c;P[i]=pp;P[:,i]=pp
        hx=['#%02X%02X%02X'%tuple(int(round(v*255)) for v in np.clip(lab2rgb(x),0,1)) for x in X];Y=rgb2lab(np.array([[int(v[i:i+2],16) for i in(1,3,5)] for v in hx])/255.);D=de(Y[:,None],Y[None]);D[np.arange(n),np.arange(n)]=99
        t=co.sum()+pen(D).sum()/2
        if best is None or t<best[0]: best=(t,dict(zip(cs,hx)),float(D.min()),float(co.sum()/n))
    return k,best,n
if __name__=='__main__':
    E=json.load(open(H+'/events.json'));goal=float(sys.argv[1]) if len(sys.argv)>1 else 20;only=sys.argv[2:]
    J=[(k,v['rows'],v['pal0'],goal) for k,v in E.items() if not only or k in only]
    with Pool(3) as P:
        for k,(t,pl,m,c),n in P.imap_unordered(one,J): E[k].update(pal=pl,de=round(m,1),drift=round(c,2));print(k,n,round(m,1),round(c,2),flush=True)
    out=os.environ.get('OUT',H+'/events.json');json.dump(E,open(out,'w'),ensure_ascii=False)
