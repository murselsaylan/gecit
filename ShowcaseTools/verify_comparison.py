# From repository root with both Unity captures and the encoded comparison present.
import pathlib,re,numpy as np,subprocess
def compare():
 def path(f):
  lines=pathlib.Path(f+'Walk.log').read_text(encoding='utf8',errors='replace').splitlines()
  assert any(x.startswith("PASS walk") for x in lines)
  return [x.split(' stage')[0] for x in lines if x.startswith('FRAME ')]
 l,r=path('Base3'),path('Gorge')
 assert len(r)==12 and l==r,(l,r)
 print("PASS matched 12 sampled positions 5 seconds apart")
 for name in ['Baseline150','Gorge150']:
  d=pathlib.Path('Gecit/Logs')/name
  assert all((d/('%04d.jpg'%n)).stat().st_size>2048 for n in range(1800))
  x=np.fromfile(d/'mix.raw','<f4').reshape(-1,2)
  assert np.isfinite(x).all() and 0.01<abs(x).max()<1 and np.mean(abs(x[:,0]-x[:,1]))>.00001
  print('PASS',name,'1800 nonempty frames and stereo audio',len(x),'sample frames')
compare()
def track(n):
 return np.frombuffer(subprocess.check_output(['ffmpeg','-v','error','-i','Gecit-3.mp4','-map','0:a:'+str(n),'-f','f32le','-ar','12000','-ac','1','-']),np.float32)
a,b,c=map(track,range(3))
for j in range(6):
 sl=slice((10*j+1)*12000,(10*j+9)*12000)
 r=np.corrcoef([a[sl],b[sl],c[sl]])[0,1:]
 print(j*10,r.round(3))
 assert r[j%2]>.97
print("PASS six timed listening segments verified against individual tracks")
