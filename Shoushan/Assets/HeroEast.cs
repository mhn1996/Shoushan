using System;
using System.IO;
using UnityEngine;

// Development-only east study. All slots are appended after the original 383.
// This sheet stays outside the player. A normal launch never reads it.
internal sealed class HeroEast {
    internal const int First=383, Count=20, W=48, H=44;
    internal static readonly int[] Lengths={4,8,4,4};
    internal const int Idle=0, Walk=4, Cast=12, Dash=16;
    internal static bool Enabled=>Has("-heroC")||Has("-reviewHeroC");
    static bool Has(string flag)=>Array.IndexOf(Environment.GetCommandLineArgs(),flag)>=0;
    internal static Texture2D[] Load(Texture2D[] original,bool testMissing=false){
        var sheet=new Texture2D(2,2,TextureFormat.RGBA32,false);
        var all=new Texture2D[First+Count];
        original.CopyTo(all,0);
        try{
            var path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../art/hero-v2/c/east.png"));
            if(!sheet.LoadImage(File.ReadAllBytes(path))||sheet.width!=W*8||sheet.height!=H*4)
                throw new InvalidDataException("expected 384x176");
            int slot=First;
            for(int row=0;row<4;row++)for(int col=0;col<Lengths[row];col++){
                var pixels=sheet.GetPixels(col*W,(3-row)*H,W,H);
                if(testMissing&&slot==First+1)Array.Clear(pixels,0,pixels.Length);
                int top=0,bottom=H;
                for(int i=0;i<pixels.Length;i++){
                    if(pixels[i].a==0)continue;
                    if(i%W==0||i%W==W-1||pixels[i].a<1)throw new InvalidDataException("edge or alpha "+slot);
                    bottom=Math.Min(bottom,i/W);top=Math.Max(top,i/W);
                }
                if(bottom!=5||top>=H-1||top<31)throw new InvalidDataException("sole or height "+slot);
                var f=all[slot++]=new Texture2D(W,H,TextureFormat.RGBA32,false);
                f.SetPixels(pixels);f.Apply();
            }
            return all;
        }catch(Exception e){
            for(int i=First;i<all.Length;i++)if(all[i])UnityEngine.Object.Destroy(all[i]);
            if(testMissing && e.Message=="sole or height "+(First+1))Debug.Log("Hero C missing frame fallback PASS");
            else Debug.LogWarning("Hero C disabled, using SwordImmortal: "+e.Message);
            return original;
        }finally{UnityEngine.Object.Destroy(sheet);}
    }

    Defense owner;
    bool cave;
    int tick, start, action, direction;
    internal int Sample(Defense g,bool walking,int facing,int dashDirection,int dashRemaining){
        bool reset=owner!=g||cave!=g.cave||tick>g.tick;
        if(reset){
            owner=g;cave=g.cave;direction=facing;action=-1;
        }
        tick=g.tick;
        int next=Idle;
        if(dashRemaining>0){
            direction=dashDirection;next=Dash;
        }else if(walking){
            direction=facing;next=Walk;
        }else{
            int latest=-1,best=3;
            foreach(var shot in g.fx){
                if(shot.skill<0||shot.skill>2||shot.until<=tick||shot.until>tick+6||shot.to==shot.from)continue;
                if(shot.until<latest||shot.until==latest&&shot.skill>=best)continue;
                latest=shot.until;best=shot.skill;direction=Actors.Direction(shot.to-shot.from);
            }
            if(latest>=0){next=Cast;start=latest-6;}
        }
        if(next!=action&&next!=Cast)start=tick;
        action=next;
        int elapsed=tick-start;
        if(direction!=0)return -1;
        if(action==Dash)return Dash+(8-dashRemaining)/2;
        if(action==Walk)return Walk+elapsed/3%8;
        if(action==Cast)return Cast+(elapsed==0?0:elapsed<3?1:elapsed==3?2:3);
        return Idle+elapsed/10%4;
    }
    internal int Facing=>direction;
}
