import os
ROOT=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..'))
import numpy as np, math, json
from PIL import Image, ImageDraw, ImageFilter, ImageEnhance
from scipy import ndimage as nd
S=os.environ['EGG_OUT'].rstrip('/')+'/'
E=ROOT+'/content/events/easter/scenes/'
D=ROOT+'/client/Assets/Bloomlings/Art/Decor/Resources/Decor/'
W,H=1080,9600
c=lambda s:np.array([int(s[i:i+2],16) for i in (1,3,5)],np.float32)/255
def egg(hh,base,pat,ink,ink2=None,tilt=0,band=None,seed=0):
    """A painted egg hh px tall: an egg-shaped solid lit from the upper left, its pattern wrapped round it."""
    n=int(hh*2.1); y,x=np.mgrid[0:n,0:n].astype(np.float32); u=(x-n/2)/hh; v=(y-n/2)/hh  # 2x supersampled units: egg height .95
    a=math.radians(tilt); u,v=(u*math.cos(a)+v*math.sin(a))*1.0,(-u*math.sin(a)+v*math.cos(a))
    v=v/.98; r=.75*np.sqrt(np.clip(1-v*v*1,0,1))*(1+.2*v)*1.0     # half width at height v (-1 top, 1 foot)
    ins=(np.abs(v)<1)&(np.abs(u)<r)
    s=np.where(ins,u/np.maximum(r,1e-4),0); lon=np.arcsin(np.clip(s,-1,1)); nz=np.sqrt(np.clip(1-s*s,0,1))
    sl=-v/np.sqrt(np.clip(1-v*v,.02,1))*.75*(1+.24*v)*1.03+.75*np.sqrt(np.clip(1-v*v,0,1))*.24
    nx,ny,nzz=s,-(-sl)*-1*0+(-sl),nz; L=np.sqrt(nx*nx+sl*sl+nz*nz); nx,ny,nzz=nx/L,-sl/L,nz/L
    ny=np.where(True,-sl/L,0)
    b=c(base); col=np.broadcast_to(b,(n,n,3)).copy(); K=c(ink); K2=c(ink2 or ink)
    def put(m,k): 
        m=nd.gaussian_filter(m.astype(np.float32),1.1)[...,None]; col[:]=col*(1-m)+k*m
    la=lon/(math.pi/2)
    if pat=='dots':
        for i,row in enumerate(np.arange(-.86,1,.29)):
            for j in np.arange(-1.6,1.7,.5): 
                cx=j+(.25 if i%2 else 0); q=np.maximum(np.sqrt(np.clip(1-row*row,0,1)),.3)
                put(((la-cx)*1.35*q)**2+((v-row)*1.0)**2<.0085,K)
    if pat=='stripes':
        for k,row in enumerate(np.arange(-.75,.95,.3)): put(np.abs(v-row+.03*np.cos(lon*1.0))<(.055 if k%2 else .085),K if k%2 else K2)
    if pat=='zig':
        for k,row in enumerate((-.45,.02,.5)):
            z=.09*(2*np.abs(((la*2.1)%1)-.5)*2-1); put(np.abs(v-row-z)<.055,K if k%2 else K2)
        for row in (-.72,-.21,.27,.76): 
            for j in np.arange(-1.5,1.6,.38): put(((la-j)*1.2*math.sqrt(1-row*row))**2+(v-row)**2<.0022,K2 if row in(-.72,.27) else K)
    if pat in('stars','flowers'):
        for i,row in enumerate((-.62,-.14,.36,.8)):
            for j in np.arange(-1.5,1.6,.62):
                cx=j+(.31 if i%2 else 0); q=math.sqrt(1-row*row); du=(la-cx)*1.35*q; dv=v-row; ang=np.arctan2(dv,du); rad=np.hypot(du,dv)
                if pat=='stars': put(rad<.075*(1+.42*np.cos(5*(ang+math.pi/2)))*1.25,K)
                else: put(rad<.105*(.72+.32*np.abs(np.cos(2.5*ang))),K); put(rad<.034,K2)
    if band:
        m=np.abs(v-.08+.05*np.cos(lon))<.105; B=c(band); put(m,B*.62); m2=np.abs(v-.08+.05*np.cos(lon))<.082; put(m2,B); put(np.abs(v-.045+.05*np.cos(lon))<.016,np.minimum(B*1.35,1))
    l=np.array([-.48,-.62,.62]); l/=np.linalg.norm(l); lam=np.clip(nx*l[0]+ny*l[1]+nzz*l[2],0,1)
    sh=.56+.55*lam; rim=np.clip(1-nzz,0,1)**2.4; out=col*sh[...,None]; out=out*(1-.25*rim[...,None])+np.array([.5,.75,.35])*.12*(np.clip(ny,0,1)*rim)[...,None]
    hv=l+np.array([0,0,1]); hv/=np.linalg.norm(hv); sp=np.clip(nx*hv[0]+ny*hv[1]+nzz*hv[2],0,1); out=out+(.55*sp**38+.16*sp**8)[...,None]
    im=Image.fromarray((np.clip(np.dstack([out,nd.gaussian_filter(ins.astype(np.float32),.7)]),0,1)*255).astype(np.uint8),'RGBA')
    im=im.crop(im.getchannel('A').getbbox()); return im.resize((max(1,round(im.width*hh/im.height)),hh),Image.LANCZOS)
EGGS=[('#FF8FB6','dots','#FFFFFF',None),('#4AA8F0','stars','#FFE05A',None),('#FFD84A','zig','#FFFFFF','#FF8A3C'),('#B07BE6','stripes','#FFE27A','#FFFFFF'),('#7FD36B','flowers','#FFFFFF','#FFB52E'),('#FF9D52','dots','#FFF3D0',None),('#6FD6D0','zig','#FFFFFF','#FF7FB0'),('#FFF3E0','flowers','#FF86AE','#FFC83A')]
def flower(sz,pet,cen,n=5):
    k=4; q=sz*k; im=Image.new('RGBA',(q,q),0); d=ImageDraw.Draw(im); R=q*.27
    for off,f in ((q*.02,tuple(int(v*.80) for v in pet)),(0,pet)):
        for i in range(n):
            a=-math.pi/2+i*2*math.pi/n; x=q/2+math.cos(a)*q*.235; y=q/2+math.sin(a)*q*.235+off; rr=R*.82; d.ellipse([x-rr,y-rr,x+rr,y+rr],fill=f+(255,))
    d.ellipse([q*.38,q*.385,q*.62,q*.625],fill=(214,132,18,255)); d.ellipse([q*.385,q*.375,q*.615,q*.605],fill=cen+(255,)); d.ellipse([q*.43,q*.41,q*.52,q*.48],fill=(255,245,190,200))
    return im.resize((sz,int(sz*.86)),Image.LANCZOS)
if __name__=='__main__':
    w=Image.new('RGB',(1500,320),(150,205,60)); x=10
    for e in EGGS: i=egg(240,*e[:3],ink2=e[3]); w.paste(i,(x,20),i); x+=i.width+10
    for p,q in (((255,255,255),(255,200,40)),((255,140,175),(255,205,60)),((255,214,60),(255,150,30))): f=flower(50,p,q); w.paste(f,(x-1000 if x>1450 else x,265),f); x+=60
    w.save(S+'eggs.png')
