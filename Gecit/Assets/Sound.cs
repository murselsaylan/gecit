using UnityEngine;
using static UnityEngine.Mathf;

public partial class Pass {
    AudioClip[] sounds=new AudioClip[18];
    AudioSource[] channels=new AudioSource[18];
    AudioSource wind, drone, lungs;
    AudioLowPassFilter[] mufflers=new AudioLowPassFilter[18];
    float nextFracture=27, lastStride, loneStep, nextStep=42, priorSpeed;
    float windLevel=1, nextWhisper;
    int channel;
    static readonly string[] captions={"Rüzgâr","Kar eziliyor","İnce, derin bir çağrı","Boğuk insan sesi","Telsiz sinyali","Kesik, sert bir çağrı","Uğultu","Nefes","Uzakta buz çatırdıyor","Taşlar yuvarlanıyor","Yakında bir nefes","Rüzgâr tersine döndü","Kesik, boğuk heceler","İç içe geçen iki ses","Taşa sürtünen kuru bir ses","Çatallanan soluk","Boşlukta üç vuruş","Boğuk bir ses"};
    static float Bell(float x)=>Exp(-x*x);
    static AudioClip Synthesize(int id,float seconds,bool ridge=false){
        const int sr=22050;
        var data=new float[(int)(seconds*sr)];
        var rng=new System.Random(ridge?39731:8194+id);
        float low=0,mid=0,phase=0,whistle=0,peak=.001f;
        for(int i=0;i<data.Length;i++){
            float t=i/(float)sr, u=t/seconds, r=(float)rng.NextDouble()*2-1;
            low+=(r-low)*.024f;mid+=(r-mid)*.31f;
            float s=0;
            switch(id){
            case 16:
                for(int knock=0;knock<3;knock++){
                 float at=t-(knock==0?.035f:knock==1?.269f:.873f);
                 if(at>=0)s+=(knock==1?.62f:1)*(.47f*mid*Exp(-at*155)+Exp(-at*24)*(.37f*Sin(809*at)+.16f*Sin(1512*at)+.08f*Sin(2481*at))+.19f*Exp(-at*9)*Sin(454*at));}
                break;
            case 17:
                float tremor=Sin(29*t+.75f*Sin(17*t));
                float mouth=Bell((t-.35f)*5)+.56f*Bell((t-.84f)*12)+Bell((t-1.51f)*3.3f);
                phase+=(176-29*t+23*mouth+6*tremor)/sr;phase-=Floor(phase);
                float elapsedPulse=phase*.0062f;
                s=mouth*(Exp(-elapsedPulse*510)*(.48f*Sin(2*PI*(465+165*mouth)*elapsedPulse)+.23f*Sin(2*PI*(1302-277*mouth)*elapsedPulse))+.13f*mid+.29f*low);
                break;
            case 15:
                float pull=Bell((t-4)*.49f)+.76f*Bell((t-9.3f)*.32f);
                phase+=2*PI*(39+9*pull+2*Sin(.78f*t)+.62f*low)/sr;
                whistle+=2*PI*(113-23*pull+4*Sin(2*t))/sr;
                s=pull*(.34f*Sin(phase)+.17f*Sin(2.03f*phase+low)+.12f*Sin(whistle)+.6f*low)
                 +Bell((t-7.25f)*4)*(.24f*mid+.4f*Sin(phase*.86f));
                break;
            case 0:
                // Separate the distant low gusts from the directional hiss of nearby snow.
                if(ridge){
                    s=(low*2.1f+.126f*mid)*(.72f+.17f*Sin(6*PI*u)+.11f*Sin(10*PI*u+.84f));
                    break;
                }
                s=(low*1.32f+.265f*mid)*(.7f+.22f*Sin(4*PI*u)+.08f*Sin(14*PI*u))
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
            case 12:
                // Interrupted glottal pulses with shifting mouth resonances, no words.
                float gate=Bell((t-.31f)*10)+.65f*Bell((t-.57f)*17)+.9f*Bell((t-1.23f)*6)+.4f*Bell((t-1.97f)*19);
                phase+=(87+23*Sin(5*t)+6*Sin(t*39))/sr;phase-=Floor(phase);
                float pulse=phase*.0108f;
                s=gate*(Exp(-410*pulse)*(.48f*Sin(2*PI*(490+157*Sin(t*9))*pulse)+.28f*Sin(2*PI*(1260+365*Sin(t*4))*pulse))+.1f*mid+.21f*low);
                break;
            case 13:
                // Two irregular sources diverge, then choke off at the same instant.
                phase+=2*PI*(74+14*Sin(t*4)+3*Sin(t*19))/sr;
                whistle+=2*PI*(321-97*Sin(t*1.8f)+28*Sin(t*8)+6*Sin(t*54))/sr;
                s=(Bell((u-.44f)*4)+.39f*Bell((u-.8f)*14))*(.13f*Sin(phase+.7f*Sin(whistle))+.051f*Sin(whistle)+.018f*Sin(whistle*2.06f)+low*.37f);
                break;
            case 14:
                float scrape=Bell((u-.18f)*16)+.64f*Bell((u-.44f)*23)+.84f*Bell((u-.74f)*7);
                phase+=2*PI*(112+62*Sin(t*3.9f)+9*Sin(t*47))/sr;
                s=scrape*((mid-low)*(.12f+.38f*Pow(Abs(Sin(phase*.34f)),6))+low+.035f*Sin(phase));
                break;
            case 9:
                // Damped clusters of stone impacts with decreasing intervals.
                for(int j=0;j<12;j++){
                    float elapsed=t-.09f-3.4f*(1-Pow(.84f,j));
                    if(elapsed>=0)s+=Exp(-elapsed*(15+j))*(.7f*mid+low+.17f*Sin(elapsed*(1120+j*431)))*(.97f-.049f*j);
                }break;
            case 10:
                phase+=2*PI*(118+8*Sin(t*4))/sr;
                s=(mid-low)*(.5f*Bell((u-.23f)*9)+.68f*Bell((u-.67f)*5))+
                   (.23f*low+.043f*Sin(phase))*Bell((u-.61f)*6);
                break;
            case 11:
                phase+=2*PI*(182+67*Sin(PI*u)+12*Sin(t*2.8f))/sr;
                s=(low*1.4f+.14f*mid+.04f*Sin(phase)+.018f*Sin(2.02f*phase))*Pow(Sin(PI*u),2);break;
            case 8:
                // Ice stress release: a brief fracture and a dispersing tail.
                float burst=Bell((t-.12f)*60)+.58f*Bell((t-.28f)*35)+.37f*Bell((t-.71f)*26);
                phase+=2*PI*(58+410*Exp(-4*t)+3*Sin(11*t))/sr;
                s=burst*(mid+.7f*low)+(.7f*low+.052f*Sin(phase)+.028f*Sin(phase*1.713f))*Exp(-1.14f*t)*Clamp01(t*8);
                break;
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
    AudioSource Loop(int id,AudioClip layer=null){
        var src=Node(captions[id],transform,Vector3.zero).gameObject.AddComponent<AudioSource>();
        src.clip=layer?layer:sounds[id];src.volume=0;src.loop=true;src.Play();return src;
    }
    void SoundSetup(){
        AirborneSnow();
        float[] lengths={8,.41f,3.8f,1.18f,.56f,2,4,4.5f,4.2f,3.9f,2.76f,5.6f,2.45f,3.64f,2.7f,13.8f,1.49f,2.06f};
        for(int i=0;i<lengths.Length;i++)sounds[i]=Synthesize(i,lengths[i]);
        wind=Loop(0);drone=Loop(6);lungs=Loop(7);FieldSetup();BeginSquall();WindMap();
        for(int i=0;i<channels.Length;i++){
            var s=channels[i]=Node("Yankı",transform,Vector3.zero).gameObject.AddComponent<AudioSource>();
            mufflers[i]=s.gameObject.AddComponent<AudioLowPassFilter>();
            s.dopplerLevel=0;s.rolloffMode=AudioRolloffMode.Linear;s.maxDistance=130;s.minDistance=2;
        }
    }
    void Voice(int id,Vector3 p,float volume,float pitch,float delay,bool local){
        Cue(id,p,volume,pitch,delay,local);
        int slot=channel++%channels.Length;var src=channels[slot];src.Stop();
        float dist=(p-pos).magnitude;
        bool obstructed=!local&&Physics.Linecast(pos+Vector3.up,p+Vector3.up);
        mufflers[slot].cutoffFrequency=local?20000:obstructed?1050:delay>0?2380:Max(2850,15000-dist*112);
        if(id==3||id==12||id==17)mufflers[slot].cutoffFrequency=Min(mufflers[slot].cutoffFrequency,local?1650:1350+210*Sin(clock));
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
        Uncanny(dt);
        windLevel=MoveTowards(windLevel,Clamp01(quiet*(1-hush)),.47f*dt);
        gust=Clamp01(.52f+.27f*Sin(clock*.45f)+.25f*Sin(.177f*clock+pos.z*.07f)+.12f*Sin(.88f*clock));
        Blow(dt);
        float open=Deep(pos)?.71f:1;
        wind.volume=(.11f+windLevel*(.14f+.23f*gust))*open;
        wind.pitch=.86f+.21f*gust;
        WindTick(dt);
        float dip=Max(WindDip(),mountainMute);wind.volume*=1-.78f*dip;ridgeWind.volume*=1-.81f*dip;
        if(CanUnsettle()&&quiet>.8f&&clock>nextFracture){incidentUntil=clock+5;
            float dir=Sin(clock*27)>0?1:-1;
            var source=pos+V(dir*38,-5,24*Sin(clock));
            Play(8,source,Ice(pos)?.73f:.44f);
            nextFracture=clock+49+29*(1+Sin(pos.z*.23f));
        }
        // A delayed footfall after stopping never enters sensing or memory.
        if(speed>.33f)lastStride=clock;
        if(CanUnsettle()&&clock>nextStep&&priorSpeed>.33f&&speed<=.33f&&stress>.18f&&quiet>.65f){
            loneStep=lastStride+incidents.Next(46,120)*.01f;nextStep=clock+39;incidentUntil=clock+5;
        }
        priorSpeed=speed;
        if(loneStep>0&&clock>loneStep){
            if(speed<.1f&&quiet>.65f)Play(1,pos+Quaternion.Euler(0,yaw,0)*V(3,.25f,-7),.35f);
            loneStep=0;
        }
        drone.volume=(.031f+.045f*stress+.044f*hush)*(.34f+.66f*windLevel);
        if((sequence==5||sequence==6)&&beat==3){wind.volume*=.043f;ridgeWind.volume*=.038f;drone.volume*=.08f;}
        drone.pitch=.93f+.07f*windLevel;
        lungs.pitch=1+.44f*stress+.66f*(1-stamina);
        lungs.volume=.04f+.21f*stress+.14f*(1-stamina)+.12f*(1-windLevel);
        FieldMix(dt);CryMix();Regulate(dt);
        if(CanUnsettle()&&stress>.53f&&clock>nextWhisper){incidentUntil=clock+7;
            nextWhisper=clock+incidents.Next(24,49);
            Play(3,pos+V(17*Sin(clock),4,-17*Cos(clock)),.34f);
        }
    }
}
