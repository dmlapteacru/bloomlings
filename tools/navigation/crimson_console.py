import sys, numpy as np
from PIL import Image, ImageDraw, ImageFilter
wood_path, out = sys.argv[1], sys.argv[2]
W,H=1974,456; S=2; w,h=W*S,H*S
def rr(box,r,fill,size=(w,h)):
    m=Image.new('L',size,0); ImageDraw.Draw(m).rounded_rectangle(box,r,fill=fill); return m
def grad(c0,c1,y0,y1):
    t=np.clip((np.arange(h)-y0)/max(1,(y1-y0)),0,1)[:,None,None]
    c=np.array(c0,float)*(1-t)+np.array(c1,float)*t
    return np.broadcast_to(c,(h,w,3)).copy()
hx=lambda s:tuple(int(s[i:i+2],16) for i in (1,3,5))
R=80*S
img=np.zeros((h,w,3)); alpha=np.zeros((h,w))
def put(mask,col):
    global img,alpha
    m=np.asarray(mask,float)[...,None]/255
    img=img*(1-m)+col*m; alpha=np.maximum(alpha,m[...,0])
# outer outline
put(rr((0,0,w-1,h-1),R,255), grad(hx('#5a0a1c'),hx('#3c0612'),0,h))
# front lip (bottom thickness)
put(rr((5*S,5*S,w-1-5*S,h-1-5*S),R-5*S,255), grad(hx('#a01a36'),hx('#6a0c22'),0,h))
# face (top, sitting above the front lip)
face=(9*S,9*S,w-1-9*S,h-1-34*S)
put(rr(face,R-9*S,255), grad(hx('#b52542'),hx('#86102b'),0,int(h*.85)))
# upper gloss band
band=rr((14*S,13*S,w-1-14*S,int(h*.30)),R-14*S,255).filter(ImageFilter.GaussianBlur(12*S))
b=np.asarray(band,float)[...,None]/255*.2
img=img*(1-b)+np.array(hx('#ff8aa0'),float)*b
# the stripe: an inner lighter line round the face
line=Image.new('L',(w,h),0); d=ImageDraw.Draw(line)
ins=26*S
d.rounded_rectangle((ins,ins,w-1-ins,h-1-34*S-ins+12*S),R-ins,outline=255,width=6*S)
l=np.asarray(line.filter(ImageFilter.GaussianBlur(1.2*S)),float)[...,None]/255
img=img*(1-l*.95)+np.array(hx('#ef6f88'),float)*l*.95
# shadow just under the line, inside
sh=Image.new('L',(w,h),0); ImageDraw.Draw(sh).rounded_rectangle((ins+6*S,ins+6*S,w-1-ins-6*S,h-1-34*S-ins+12*S+4*S),R-ins,outline=255,width=4*S)
s_=np.asarray(sh.filter(ImageFilter.GaussianBlur(3*S)),float)[...,None]/255*.35
img=img*(1-s_)
# wood grain from the owner's console, as a faint texture
wood=Image.open(wood_path).convert('RGBA').crop((12,155,12+1974,155+456)).resize((w,h))
lum=np.asarray(wood.convert('L'),float)
mid=lum[int(h*.35):int(h*.7), int(w*.2):int(w*.8)]
tex=np.tile(mid,(int(np.ceil(h/mid.shape[0])),int(np.ceil(w/mid.shape[1]))))[:h,:w]
blur=np.asarray(Image.fromarray(tex.astype(np.uint8)).filter(ImageFilter.GaussianBlur(25*S)),float)
hp=(tex-blur)/255
faceM=np.asarray(rr(face,R-9*S,255),float)/255
img=img*(1+hp[...,None]*0.55*faceM[...,None])
out_img=np.dstack([np.clip(img,0,255),alpha*255]).astype(np.uint8)
pic=Image.fromarray(out_img,'RGBA').resize((W,H),Image.LANCZOS)
canvas=Image.new('RGBA',(1997,787),(0,0,0,0)); canvas.paste(pic,(12,155))
canvas.save(out, optimize=True)
prev=Image.new('RGB',(W,H+40),(240,230,220)); prev.paste(pic,(0,20),pic); prev.resize((W//2,(H+40)//2)).save(out.replace('.png','-preview.png'))
