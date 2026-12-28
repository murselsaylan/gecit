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
chap=[0,7,14,21,28,35,43,55,66]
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
proc=sp.Popen(['ffmpeg','-loglevel','error','-y','-f','rawvideo','-pix_fmt','rgb24','-s','720x1080','-r','24','-i','-','-i',str(root/'mix.wav'),'-i',str(root/'chapters.txt'),'-map','0:v','-map','1:a','-map_metadata','2','-map_chapters','2','-c:v','libx264','-threads','5','-preset','veryfast','-crf','21','-pix_fmt','yuv420p','-force_key_frames',','.join(map(str,chap[:-1])),'-c:a','aac','-b:a','192k','-movflags','+faststart','Gecit-Telefon.mp4'],stdin=sp.PIPE)
big,mid,small=font(43,True),font(32,True),font(23,True)
for i,(s,e) in enumerate(zip(chap,chap[1:])):
 print(titles[i],flush=True)
 for frame in range(s*24,e*24):
  local=frame/24-s
  f=root/('%04d.jpg'%frame) if i<7 else root.parent/'Take'/('%03d.jpg'%(frame-55*24))
  im=Image.open(f).convert('RGB')
  assert im.size==(1280,720),im.size

  center=640
  if i==0:
   x=max(0,min(1,(local-1.3)/2.8))
   center=round(840-405*x*x*(3-2*x))
  if i in (1,2):center=742
  if i==7:center=627
  pic=im.crop((center-360,0,center+360,720))
  im=Image.new('RGB',(720,1080),'#0b151e');im.paste(pic,(0,156))
  d=ImageDraw.Draw(im)
  d.text((34,43),'G E Ç İ T     /     SAHA KAYDI',font=small,fill=accent,anchor='lm')
  d.text((686,43),'%02d   /   08'%(i+1),font=small,fill=white,anchor='rm')
  d.text((32,103),titles[i],font=big,fill=white,anchor='lm')
  line=next(line for t,line in reversed(cues[i]) if local>=t)
  lines=['']
  for word in line.split():
   if d.textlength(lines[-1]+' '+word,font=mid)>660:lines.append('')
   lines[-1]=(lines[-1]+' '+word).strip()
  for j,l in enumerate(lines):
   d.text((360,946+43*j-(len(lines)-1)*22),l,font=mid,fill=white,anchor='mm')
  sub={5:'TAM KONDİSYONDA HEDEF HIZ',6:'SENTETİK SES   /   BEKLEMELER KISALTILDI',7:'TELEFOTO   /   KESİNTİSİZ ÇEKİM'}.get(i,'OYUN İÇİ GÖRÜNTÜ    •    STEREO')
  d.text((360,1026),sub,font=small,fill='#97b5cb',anchor='mm')
  for k in range(8):
   a=32+k*83
   d.rectangle((a,1058,a+74,1064),fill='#344458')
   if k<=i:d.rectangle((a,1058,a+74*(1 if k<i else local/(e-s)),1064),fill=accent if k==i else white)
  if frame==s*24+97:im.save(root/('mobile%d.jpg'%i),quality=95)
  proc.stdin.write(im.tobytes())
proc.stdin.close();assert proc.wait()==0
