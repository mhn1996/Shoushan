using UnityEngine;

// Five views E, SE, S, NE, N. Keep both soles on the same baseline.
// Width includes space for the drawn blade and the trailing ribbons.
static class SwordImmortal {
    public const int W=48,H=40;
    public const float Scale=1.36f;
    static readonly Color32[] colors={
        new Color32(0,0,0,0),new Color32(16,17,36,255),new Color32(33,34,57,255),
        new Color32(65,68,100,255),new Color32(114,124,161,255),new Color32(178,193,217,255),
        new Color32(224,234,244,255),new Color32(255,252,241,255),new Color32(13,100,112,255),
        new Color32(32,189,166,255),new Color32(143,255,219,255),new Color32(182,111,54,255),
        new Color32(255,215,113,255),new Color32(208,132,101,255),new Color32(255,219,181,255)
    };
    public static Texture2D Make(int view,int pose){
        var pixels=new byte[W*H];
        void Dot(int x,int y,int c){
            x+=W/2;
            if(x>=0&&x<W&&y>=0&&y<H)pixels[(H-1-y)*W+x]=(byte)c;
        }
        void Row(int x,int end,int y,int c){
            for(int i=x;i<=end;i++)Dot(i,y,c);
        }
        void Stroke(int x,int y,int u,int v,int c,int width=1){
            int n=Mathf.Max(1,Mathf.Abs(x-u),Mathf.Abs(y-v));
            for(int i=0;i<=n;i++){
                int xx=x+Mathf.RoundToInt((u-x)*i/(float)n);
                int yy=y+Mathf.RoundToInt((v-y)*i/(float)n);
                for(int k=0;k<width;k++)Row(xx-width/2,xx+(width-1)/2,yy+k-width/2,c);
            }
        }
        bool side=view==0,rear=view>=3,straight=view==2||view==4,cast=pose==3;
        int step=pose==1?1:pose==2?-1:0;
        int wind=step+(cast?2:0);
        int shift=straight?0:side?3:2;
        // Boots and open split hem.
        for(int i=-1;i<=1;i+=2){
            int foot=i*(straight?3:step==0?3:5),y=38-(step*i>0?3:0);
            Stroke(i*2,30,foot,y,2,4);
            Row(foot-2,foot+(straight?1:3),y,1);
            Row(foot-1,foot+1,y-1,3);Dot(foot+1,y-1,11);
        }
        for(int y=21;y<=34;y++){
            int w=4+(y-21)*4/10;
            int l=-w-(straight?0:(y-21)/3),r=w-(side?3:0);
            Row(l,r,y,4);Row(l+2,r-1,y,5);Row(l+4,r-2,y,6);
            if(y<33)Row(l+5,0,y,7);
            int fold=shift+(y-21)*(step-1)/5;
            Row(fold-1,fold,y,5);Row(fold+1,fold+2,y,7);
            if(y>=32)Dot(l+2,y,12);
        }
        Stroke(-3,22,-7-shift,32,5,2);
        Stroke(-2,22,-5-shift,31,7);
        Stroke(-3,22,-6,29-wind,8,2);
        Stroke(-6,29-wind,-12-shift,33-wind,9,2);
        Stroke(-12-shift,33-wind,-15-shift,32-wind,10);
        // Shoulders, lapels, sash and jade clasp.
        for(int y=15;y<=22;y++){
            int w=y<18?6:4;
            Row(-w,w,y,5);Row(-w+2,w-1,y,7);
        }
        if(!rear){
            Stroke(-3+shift,15,shift,20,2,2);Stroke(shift+3,15,shift-2,21,3,2);
            Stroke(shift+2,15,shift-3,21,5);
        }
        Row(-5,5,21,11);Row(-5,5,22,2);Row(-5,5,23,3);
        Row(shift-2,shift+2,22,12);Dot(shift,22,9);Dot(shift,21,10);
        Stroke(shift+1,23,shift+step,28,8);Dot(shift+step,28,12);
        // Bell sleeves. The sword hand extends during a stationary cast.
        int grip=0,hand=0;
        for(int i=-1;i<=1;i+=2){
            int ex=i*(side?4:7)-step,ey=24;
            if(i==1&&cast){ex=straight?8:11;ey=rear?13:side?17:20;}
            int sx=i*(side?2:5);
            Stroke(sx,17,ex,ey,4,6);Stroke(sx,16,ex,ey-1,5,5);
            Stroke(sx,16,ex,ey-2,7,3);
            Stroke(ex-2,ey,ex+2,ey,8);Row(ex-1,ex+1,ey+1,13);Dot(ex,ey+1,14);
            if(i==1){grip=ex;hand=ey+1;}
        }
        // Topknot and trailing hair.
        void Tail(){
            int u=straight&&rear?-2:-10;
            int v=straight&&rear?-4:-14-wind;
            Stroke(-2,4,u,9,1,5);Stroke(u,9,v,16-wind,2,5);
            Stroke(v,16-wind,v+2,21-wind,2,3);Stroke(v+2,21-wind,v-2,24-wind,1);
            Stroke(-3,3,u,8,3);Stroke(u,8,v-1,15-wind,3);
            Stroke(-3,4,u-3,6-wind,8,2);Stroke(u-3,6-wind,v-3,5-wind,9);
            Dot(u-2,5-wind,10);
        }
        if(!rear||!straight)Tail();
        for(int y=4;y<=15;y++){
            int w=y==4||y==15?3:y<7||y>13?5:6;
            Row(-w,w,y,1);Row(-w+1,w-1,y,2);
        }
        Stroke(-5,8,-2,6,3);Row(-2,2,6,3);Dot(3,7,4);Dot(-3,7,4);
        if(!rear||!straight){
            int left=rear?5:side?1:straight?-4:-2;
            int right=straight?4:6;
            for(int y=10;y<=15;y++){
                int edge=y==15?1:0;
                Row(left,right-edge,y,13);Row(left+1,right-edge,y,14);
            }
            if(!rear){
                int eye=side?4:straight?2:1;
                Stroke(eye,11,eye,12,1);Dot(eye,12,3);
                if(!side)Stroke(straight?-2:5,11,straight?-2:5,12,1);
                Stroke(left,9,left+1,12,2);Stroke(left+3,9,left+2,10,2);
                Dot(right-1,10,2);Dot(shift,14,13);
            }
            Stroke(left-1,9,left-2,16,1);
        }
        if(rear&&straight)Tail();
        Row(-4,1,2,2);Row(-5,2,3,1);Row(-3,0,1,3);
        Row(-4,1,4,8);Row(-3,0,4,9);Dot(-1,4,10);Dot(1,4,12);
        int dx=cast?11:straight?6:10,dy=cast?(rear?-10:side?-3:9):(rear?-12:11);
        Stroke(grip-2,hand-(dy>0?2:-2),grip,hand,2,2);
        Stroke(grip,hand,grip+dx,hand+dy,8,3);
        Stroke(grip,hand,grip+dx,hand+dy,10,2);
        Stroke(grip,hand,grip+dx,hand+dy,7);
        int n=dy>0?-1:1;
        Stroke(grip-2,hand-2*n,grip+2,hand+2*n,11,2);
        Stroke(grip-2,hand-2*n,grip+2,hand+2*n,12);Dot(grip,hand,9);
        var rgba=new Color32[pixels.Length];
        for(int i=0;i<pixels.Length;i++){
            int x=i%W;
            bool edge=pixels[i]==0&&((x>0&&pixels[i-1]>0)||(x<W-1&&pixels[i+1]>0)||
                (i>=W&&pixels[i-W]>0)||(i<pixels.Length-W&&pixels[i+W]>0));
            rgba[i]=colors[edge?1:pixels[i]];
        }
        var tex=new Texture2D(W,H,TextureFormat.RGBA32,false);
        tex.SetPixels32(rgba);tex.Apply(false,false);return tex;
    }
}
