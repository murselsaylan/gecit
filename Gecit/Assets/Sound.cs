using UnityEngine;
using static UnityEngine.Mathf;

public partial class Pass {
    AudioClip[] sounds=new AudioClip[8];
    AudioSource[] channels=new AudioSource[18];
    AudioSource wind, drone, lungs;
    float windLevel=1, nextWhisper;
    int channel;
    static readonly string[] captions={"Rüzgâr","Kar eziliyor","İnce, derin bir çağrı","Boğuk insan sesi","Telsiz sinyali","Kesik, sert bir çağrı","Uğultu","Nefes"};
    static float Bell(float x)=>Exp(-x*x);
    static AudioClip Synthesize(int id,float seconds){
        const int sr=22050;
        var data=new float[(int)(seconds*sr)];
        var rng=new System.Random(8194+id);
        float low=0,mid=0,phase=0,whistle=0,peak=.001f;
        for(int i=0;i<data.Length;i++){
            float t=i/(float)sr, u=t/seconds, r=(float)rng.NextDouble()*2-1;
            low+=(r-low)*.024f;mid+=(r-mid)*.31f;
            float s=0;
            switch(id){
            case 0:
                s=(low*1.9f+.16f*mid)*(.7f+.22f*Sin(4*PI*u)+.08f*Sin(14*PI*u))
                   +.024f*Sin(2*PI*385*t+4*Sin(6*PI*u));
                break;
            case 1:
                float grit=.34f+.66f*Pow(Abs(Sin(122*t+Sin(53*t))),6);
                s=Exp(-9*t)*(low*2+mid*.6f*grit+.26f*Sin(410*t+6*Sin(24*t)))
                  +.62f*Bell((t-.18f)*18)*mid*grit; break;
            case 2: case 5:
                float curve=Sin(PI*u+.41f*Sin(PI*2*u));
                phase+=2*PI*(51+31*curve+1.6f*Sin(27*t))/sr;
                whistle+=2*PI*(640+460*curve+40*Sin(24*t))/sr;
                s=Sin(PI*u)*(.37f*Sin(phase)+.28f*Sin(2*phase)+.16f*Sin(phase*4+.7f*Sin(phase))
                   +.075f*Sin(whistle)+.06f*Sin(whistle*1.005f)+.19f*low);
                if(id==5)s*=.25f+.75f*Pow(Abs(Sin(PI*u*3)),.6f);
                break;
            case 3:
                // Glottal pulses through moving vowel formants. No recorded speech.
                phase+= (148+38*Sin(4*u)+2*Sin(31*t))/sr;
                phase-=Floor(phase);
                float a=Bell((u-.24f)*8), b=Bell((u-.59f)*6), c=Bell((u-.83f)*10);
                float age=phase/164;
                s=(a+b+.55f*c)*Exp(-390*age)*(.49f*Sin(2*PI*(320+405*b)*age)
                   +.3f*Sin(2*PI*(1050+910*a+380*c)*age)+.14f*Sin(2*PI*2640*age))
                  +.12f*mid*Bell((u-.1f)*12)+.05f*low; break;
            case 4:
                s=.2f*mid+.11f*r+.22f*Sin(2*PI*940*t)*(Bell((u-.21f)*20)+Bell((u-.54f)*20));break;
            case 6:
                s=.42f*Sin(2*PI*56*t)+.32f*Sin(2*PI*56.5f*t)+.18f*Sin(2*PI*112*t+Sin(PI*t))+.18f*low;
                break;
            case 7:
                s=(mid-low)*(.51f*Bell((u-.21f)*8)+.24f*Bell((u-.67f)*6))+low*Bell((u-.66f)*6);
                break;
            }
            data[i]=s*Clamp01(Min(t,seconds-t)*(id==1?100:24));
            peak=Max(peak,Abs(data[i]));
        }
        for(int i=0;i<data.Length;i++) data[i]*=.68f/peak;
        var clip=AudioClip.Create(captions[id],data.Length,1,sr,false);
        clip.SetData(data,0);return clip;
    }
    AudioSource Loop(int id){
        var src=Node(captions[id],transform,Vector3.zero).gameObject.AddComponent<AudioSource>();
        src.clip=sounds[id];src.volume=0;src.loop=true;src.Play();return src;
    }
    void SoundSetup(){
        float[] lengths={8,.41f,3.8f,1.18f,.56f,2,4,4.5f};
        for(int i=0;i<lengths.Length;i++)sounds[i]=Synthesize(i,lengths[i]);
        wind=Loop(0);drone=Loop(6);lungs=Loop(7);
        for(int i=0;i<channels.Length;i++){
            var s=channels[i]=Node("Yankı",transform,Vector3.zero).gameObject.AddComponent<AudioSource>();
            s.dopplerLevel=0;s.rolloffMode=AudioRolloffMode.Linear;s.maxDistance=130;s.minDistance=2;
        }
    }
    void Voice(int id,Vector3 p,float volume,float pitch,float delay,bool local){
        var src=channels[channel++%channels.Length];src.Stop();
        src.transform.position=p;src.spatialBlend=local?0:1;src.clip=sounds[id];src.pitch=pitch;
        src.volume=Clamp01(volume);src.PlayDelayed(delay);
    }
    void Play(int id,Vector3 p,float volume){
        bool local=(pos-p).sqrMagnitude<2;
        float tone=id==1?(Ice(p)?1.39f:Deep(p)?.77f:1)+.08f*Sin(clock*45):1;
        if(!local&&Physics.Linecast(cam.transform.position,p+Vector3.up))volume*=.39f;
        Voice(id,p,.68f*volume,tone,0,local);
        if(!local&&id!=1){
            Vector3 reflection=pos+V(p.x>pos.x?-23:23,7,-13);
            Voice(id,reflection,.175f*volume,tone*.986f,.47f,false);
            Voice(id,reflection+Vector3.forward*25,.08f*volume,tone*.96f,.87f,false);
        }
        if(id==1&&local)return;
        soundEvent=captions[id];
        if(subs&&notice<=0&&volume>.13f)Say(captions[id],1.8f);
    }
    void Mix(float dt){
        windLevel=MoveTowards(windLevel,Clamp01(quiet),.37f*dt);
        wind.volume=windLevel*(.26f+.06f*Sin(.61f*clock));
        drone.volume=(.031f+.045f*stress)*(.34f+.66f*windLevel);
        drone.pitch=.93f+.07f*windLevel;
        lungs.pitch=1+.44f*stress+.66f*(1-stamina);
        lungs.volume=.04f+.21f*stress+.14f*(1-stamina)+.12f*(1-windLevel);
        if(stress>.53f&&clock>nextWhisper){
            nextWhisper=clock+16;
            Play(3,pos+V(17*Sin(clock),4,-17*Cos(clock)),.34f);
        }
    }
}
