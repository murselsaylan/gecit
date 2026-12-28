using UnityEngine;
using static UnityEngine.Mathf;
public partial class Pass
{
    Texture2D chart;
    GUIStyle chartType;
    const int PaperWidth=940, PaperHeight=1240;
    static Color Ink(int r,int g,int b)=>new Color32((byte)r,(byte)g,(byte)b,255);
    readonly Color blueInk=Ink(34,68,74), vermilion=Ink(167,52,22), paperInk=Ink(236,227,201);
    void MakeMap()
    {
        chart = new Texture2D(PaperWidth,PaperHeight,TextureFormat.RGBA32,true);
        chart.wrapMode=TextureWrapMode.Clamp;
        var px=new Color32[PaperWidth*PaperHeight];
        var rng=new System.Random(4602);
        const int x0=450,z0=82;
        // Sample every 4 m before interpolation to suppress metre-scale surface noise.
        float[,] grid=new float[91,301];
        for(int i=0;i<91;i++) for(int j=0;j<301;j++) grid[i,j]=H(i*4-160,j*4-60);
        for(int y=0;y<PaperHeight;y++) {
            int z=y-z0;
            float a=PathX(z,true),b=PathX(z,false);
            for(int i=0;i<PaperWidth;i++) {
                int x=i-x0;
                Color c=paperInk;
                if(x>=-160&&x<200&&z>=-50&&z<1130){
                    int gx=(x+160)/4,gz=(z+60)/4;
                    float u=(x+160)%4*.25f,v=(z+60)%4*.25f;
                    float lh=Lerp(grid[gx,gz],grid[gx,gz+1],v),rh=Lerp(grid[gx+1,gz],grid[gx+1,gz+1],v);
                    float h=Lerp(lh,rh,u),slope=Abs(rh-lh)*.25f;
                    c=Color.Lerp(paperInk,Ink(104,132,131),Clamp01(.12f+slope*.055f+(lh-rh)*.018f));
                    if(Abs(h-Round(h/10)*10)<.26f+Min(2,slope)*.36f)c=Color.Lerp(c,Ink(126,86,52),Abs(h-Round(h/50)*50)<2?.62f:.32f);
                    if(x%100==0||z%100==0)c=Color.Lerp(c,blueInk,.34f);
                    if(Ice(V(x,0,z))&&Abs(x-a)<15)c=Ink(128,186,207);
                    if(Deep(V(x,0,z))&&Abs(x-b)<13&&(x+y)%7<3)c=Ink(162,190,188);
                    if(z>=0&&z<=1080) {
                        float d=Min(Abs(x-a),Abs(x-b));
                        if(d<6)c=paperInk;
                        if(Abs(x-a)<3)c=vermilion;
                        if(Abs(x-b)<3&&b-a>3&&z%19<13)c=blueInk;
                    }
                    if(Abs(x)<18) {
                        int dz=Min(Abs(z),Min(Abs(z-820),Abs(z-1080)));
                        int r=x*x+dz*dz;
                        if(r<289)c=r>144||r<27?vermilion:paperInk;
                    }
                    if(x==-160||x==199||z==-50||z==1129)c=blueInk;
                }
                if(i<25||i>915||y<25||y>1215)c*=.95f;
                if(i==23||i==917||y==23||y==1217)c=blueInk;
                float fold=(y+4)%414-4;
                c*=1+(float)(rng.NextDouble()-.5)*.059f+N(i*.012f,y*.012f)*.048f-.08f*Exp(-Abs(fold)*.25f)+.04f*Exp(-Abs(fold-5)*.25f)-.065f*Exp(-Abs(i-470)*.14f);
                c.a=1; px[y*PaperWidth+i]=c;
            }
        }
        chart.SetPixels32(px);chart.Apply(true,true);
    }
    void DrawMap()
    {
        var m=GUI.matrix;var tint=GUI.color;
        float sc=Min(Screen.width*.86f/PaperWidth,Screen.height*.92f/PaperHeight);
        GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f,Screen.height*.51f+Sin(clock*2)*1.6f,0),Quaternion.Euler(0,0,-2f+Sin(clock)*.34f),Vector3.one*sc)*Matrix4x4.Translate(new Vector3(-470,-620,0));
        void Rule(float x,float y,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);}
        Rule(6,10,940,1240,new Color(0,0,0,.26f));
        GUI.color=Color.white;GUI.DrawTexture(new Rect(0,0,940,1240),chart);
        if(chartType==null)chartType=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleLeft,padding=new RectOffset(),wordWrap=false};
        void Note(float x,float y,string s,int size,bool red=false){
            GUI.color=Color.white;chartType.fontSize=size;chartType.fontStyle=FontStyle.Bold;
            chartType.normal.textColor=red?vermilion:blueInk;
            GUI.Label(new Rect(x,y-25,340,50),s,chartType);}
        Note(50,80,"G E Ç İ T",44);
        Rule(50,122,200,4,blueInk);
        Note(50,160,"Eşyükselti",26);Note(50,199,"10 m",28);
        Note(724,83,"K",36,true);
        Rule(734,124,4,84,blueInk);
        for(int k=0;k<16;k++)Rule(736-k,119+3*k,k*2+1,3,vermilion);
        Rule(665,78,38,3,vermilion);
        Note(671,251,"KUZEY SIRTI",30,true);
        Note(671,287,"1 080 m",25);
        Rule(472,78,178,3,vermilion);
        Rule(664,78,3,153,vermilion);
        Rule(472,338,226,3,vermilion);
        Note(674,373,"Kaya kemeri",31,true);
        Note(674,411,"820 m",25);
        Note(50,673,"Kısa hat",32,true);
        Note(50,714,"Dik yamaç",25);
        Rule(50,748,330,3,vermilion);
        Note(674,691,"Uzun hat",32);
        Note(674,734,"Derin kar",26);
        Rule(584,767,290,3,blueInk);
        Note(50,868,"Buz",31);
        Rule(50,900,352,3,blueInk);
        Rule(50,1100,100,6,blueInk);Rule(50,1090,3,16,blueInk);Rule(149,1090,3,16,blueInk);
        Note(50,1140,"100 m",26);
        Rule(472,1158,216,3,vermilion);
        Note(674,1117,"Başlangıç",32,true);
        GUI.matrix=m;GUI.color=tint;
    }
}
