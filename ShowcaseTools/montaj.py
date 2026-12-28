from pathlib import Path
import numpy as np, soundfile as sf
import subprocess as sp
from PIL import Image,ImageFont,ImageDraw
import math
root=Path('Gecit/Logs/Showcase')
sr=48000
seconds=66
mix=np.zeros((seconds*sr,2),np.float32)
def sample(idx):
 return np.fromfile(root/(str(idx)+'.pcm') if idx>=0 else root.parent/'Ornek.raw',dtype='<f4')
def put(s,idx,gain,rate=1,pan=0,dur=None):
 x=sample(idx)
 frequency=16000 if idx<0 or idx>=16 else 22050
 if dur: x=np.tile(x,math.ceil(dur*frequency*rate/len(x))+1)
 y=np.interp(np.arange(0,len(x)-1,frequency*rate/sr),np.arange(len(x)),x)
 start=int(s*sr)
 y=y[:min(len(y),len(mix)-start,int((dur or 90)*sr))]
 pan=np.clip(pan,-.88,.88)
 mix[start:start+len(y)]+=gain*y[:,None]*np.sqrt([1-pan,1+pan])
for line in (root/'timeline.txt').read_text(encoding='utf-8-sig').splitlines():
 frame,idx,vol,pitch,delay,pan=map(float,line.split())
 t=frame/24+delay
 idx=int(idx)
 gain=vol*(.94 if idx>=16 else 1.1)
 put(t,idx,gain,pitch,pan)
 if idx>=16:
  for n in range(1,5):put(t+n*.238,idx,gain*.32**n,pitch,pan*.74)
 elif idx in (3,5,8,13,14,12):
  put(t+.48,idx,gain*.21,pitch*.99,-pan)
put(43.17,-1,.91)
# Reconstruct the game's continuous wind and breath from the actual procedural loops.
bed=np.zeros_like(mix)
mix,bed=bed,mix
put(0,0,.29,1.01,-.32,66);put(0,0,.19,.69,.38,66)
put(0,6,.085,.95,0,66);put(0,7,.096,1.05,0,66)
ts=np.arange(len(mix))/sr
for t in [0,7,14,21,28,45,58]:
 mix*=1-.66*np.clip(np.minimum((ts-t-.4)/1.4,(t+6.6-ts)/2),0,1)[:,None]
mix+=bed
put(57.34,1,.18,.86,.12);put(58.02,1,.17,.9,.1);put(63.27,1,.17,.78,.09)
chap=[0,7,14,21,28,35,43,55,66]
for t in chap:
 m=int(t*sr)
 lo=max(0,m-3200);hi=min(len(mix),m+1600)
 mix[lo:m]*=np.linspace(1,0,m-lo)[:,None];mix[m:hi]*=np.linspace(0,1,hi-m)[:,None]
mix=np.tanh(1.42*mix)*.94
sf.write(root/'mix.wav',mix,sr)
print('peaks',[(i,round(float(np.max(np.abs(mix[i*sr:j*sr]))),3)) for i,j in zip(chap,chap[1:])],flush=True)
titles=['Görünmeyen koşucu','Telsiz  /  Sessiz kalınca','Telsiz  /  Yanıt verince','Üstünden geçen gölge','Sana doğru gelen izler','Yürüyüş ve koşu','Sesini geri veren vadi','Kayanın ardında']
cues=[
[(0,'Karda sağdan sola hızlanan izlere bak.'),(4.05,'Ayak sesleri bitti. Sol yamacı dinle.')],
[(0,'Önce parazit. Ardından arkadan gelen heceler.'),(2.55,'Sessiz kalınca insan sesine benzeyen bir yanıt geliyor.')],
[(0,'Aynı yamaç. Bu kez oyuncu yayın yapıyor.'),(2.55,'Yanıt değişti. Çağrı daha sert ve daha yakın.')],
[(0,'Yukarıda bir şey görünmüyor. Karın ışığına bak.'),(3.1,'Gölge geçerken kar taneleri yukarı savruluyor.')],
[(0,'Arkada bir nefes var. Oyuncu hareketsiz.'),(3.48,'Önündeki izler adım adım sana yaklaşıyor.')],
[(0,'Yürüyüş   /   2,72 m/sn'),(2.42,'Koşu   /   6,35 m/sn'),(6.68,'Durdun. Bir adım daha duyuldu.')],
[(0,'Sentetik örnek    “Orada bir şey var.”'),(2,'İlk taklit   /   Sağ arkadan'),(5.21,'İkinci taklit   /   Soldan, daha kalın'),(8.42,'Üçüncü taklit   /   Yakından, daha tiz')],
[(0,'Yaklaşık 52 metre. Kayanın sol kenarını izle.'),(4.2,'Gövdesi duruyor. Başını izlemeye devam et.'),(8,'Geri çekilişi kesintisiz. Kamera sabit.')]]

def font(n,b=False):
 return ImageFont.truetype('C:/Windows/Fonts/segoeui'+('b' if b else '')+'.ttf',n)
big,mid,small=font(26,True),font(23,True),font(16,True)
dark=(10,20,29,218)
white=(239,246,250)
accent=(255,180,99)
meta=';FFMETADATA1\ntitle=GEÇİT · Sürprizler\n'
for i,(s,e) in enumerate(zip(chap,chap[1:])):
 meta+='[CHAPTER]\nTIMEBASE=1/1000\nSTART=%d\nEND=%d\ntitle=%s\n'%(1000*s,1000*e,titles[i])
(root/'chapters.txt').write_text(meta,encoding='utf-8')
proc=sp.Popen(['ffmpeg','-loglevel','error','-y','-f','rawvideo','-pix_fmt','rgb24','-s','1280x720','-r','24','-i','-','-i',str(root/'mix.wav'),'-i',str(root/'chapters.txt'),'-map','0:v','-map','1:a','-map_metadata','2','-map_chapters','2','-c:v','libx264','-threads','5','-preset','veryfast','-crf','17','-pix_fmt','yuv420p','-force_key_frames',','.join(map(str,chap[:-1])),'-c:a','aac','-b:a','192k','-movflags','+faststart','Gecit-Surprizler.mp4'],stdin=sp.PIPE)
for i,(s,e) in enumerate(zip(chap,chap[1:])):
 print(titles[i],flush=True)
 for frame in range(s*24,e*24):
  local=frame/24-s
  f=root/('%04d.jpg'%frame) if i<7 else root.parent/'Take'/('%03d.jpg'%(frame-55*24))
  im=Image.open(f).convert('RGB')
  assert im.size==(1280,720),im.size
  d=ImageDraw.Draw(im,'RGBA')
  label=titles[i];w=d.textlength(label,font=big)
  d.rounded_rectangle((30,28,150+w,87),radius=9,fill=dark)
  d.text((48,57),'%02d / 08'%(i+1),font=small,fill=accent,anchor='lm')
  d.text((130,56),label,font=big,fill=white,anchor='lm')
  line=next(line for t,line in reversed(cues[i]) if local>=t)
  x=d.textlength(line,font=mid)/2+23
  d.rounded_rectangle((640-x,627,640+x,677),radius=7,fill=dark)
  d.text((640,651),line,fill=white,font=mid,anchor='mm')
  if i==6:
   d.rounded_rectangle((32,96,456,133),radius=6,fill=dark)
   d.text((49,113),'TEST SESİ     /     Bekleme süreleri kısaltıldı',font=small,fill=white,anchor='lm')
  if i==5:
   d.text((640,608),'Tam kondisyonla hedef hız',font=small,fill=white,anchor='mm',stroke_width=2,stroke_fill='#132839')
  for k in range(8):
   a=31+k*153
   d.rectangle((a,697,a+144,700),fill=(18,30,39,144))
   if k<=i:d.rectangle((a,697,a+144*(1 if k<i else local/(e-s)),700),fill=accent if k==i else white)
  if frame==s*24+97:im.save(root/('preview%d.jpg'%i),quality=92)
  proc.stdin.write(im.tobytes())
proc.stdin.close();assert proc.wait()==0
