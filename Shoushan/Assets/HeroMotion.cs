using System;
using System.IO;
using UnityEngine;

// Sprite blocks run east, south, west, north. Logic retains its eight headings.
internal sealed class HeroMotion {
    internal const int First=383, Stride=20, Count=Stride*4, W=48, H=44;
    internal static readonly int[] Lengths={4,8,4,4};
    internal const int Idle=0, Walk=4, Cast=12, Dash=16;
    internal static bool Enabled=>!Has("-legacyHero");
    static bool Has(string flag)=>Array.IndexOf(Environment.GetCommandLineArgs(),flag)>=0;
    internal static Texture2D[] Load(Texture2D[] original,bool testMissing=false){
        var sheet=new Texture2D(2,2,TextureFormat.RGBA32,false);
        var all=new Texture2D[First+Count];
        original.CopyTo(all,0);
        try{
            var source=Resources.Load<TextAsset>("HeroC");
            if(!source||!sheet.LoadImage(source.bytes)||sheet.width!=W*8||sheet.height!=H*16)
                throw new InvalidDataException("expected 384x704");
            int slot=First;
            for(int row=0;row<16;row++)for(int col=0;col<Lengths[row%4];col++){
                var pixels=sheet.GetPixels(col*W,(15-row)*H,W,H);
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

    // Keep an adjacent cardinal heading across diagonal steps. When starting
    // diagonally from the opposite quadrant, prefer the side profile.
    internal static int Cardinal(int heading,int previous){
        if((heading&1)==0)return heading;
        if(((heading-previous)&7)==1||((previous-heading)&7)==1)return previous;
        return heading==1||heading==7?0:4;
    }
    // Relative to the sole in the extended cast key, in screen pixel axes.
    static readonly Vector2[] Release={new Vector2(20,-19),new Vector2(1,-3),
                                     new Vector2(-21,-19),new Vector2(-5,-33)};
    internal static Vector2 Launch(int frame)=>Release[frame/Stride];
    Defense owner;
    bool cave;
    int tick, start, action, direction;
    internal int Sample(Defense g,bool walking,int facing,int dashDirection,int dashRemaining){
        bool reset=owner!=g||cave!=g.cave||tick>g.tick;
        if(reset){
            owner=g;cave=g.cave;direction=Cardinal(facing,2);action=-1;
        }
        tick=g.tick;
        int next=Idle;
        if(dashRemaining>0){
            direction=Cardinal(dashDirection,direction);next=Dash;
        }else if(walking){
            direction=Cardinal(facing,direction);next=Walk;
        }else{
            int latest=-1,best=3,aim=direction;
            foreach(var shot in g.fx){
                if(shot.skill<0||shot.skill>2||shot.until<=tick||shot.until>tick+6||shot.to==shot.from)continue;
                if(shot.until<latest||shot.until==latest&&shot.skill>=best)continue;
                latest=shot.until;best=shot.skill;aim=Actors.Direction(shot.to-shot.from);
            }
            if(latest>=0){direction=Cardinal(aim,direction);next=Cast;start=latest-6;}
        }
        if(next!=action&&next!=Cast)start=tick;
        action=next;
        int elapsed=tick-start;
        int offset=(direction/2)*Stride;
        if(action==Dash)return offset+Dash+(8-dashRemaining)/2;
        if(action==Walk)return offset+Walk+elapsed/3%8;
        if(action==Cast)return offset+Cast+(elapsed==0?0:elapsed<3?1:elapsed==3?2:3);
        return offset+Idle+elapsed/10%4;
    }
    internal int Facing=>direction;
}
