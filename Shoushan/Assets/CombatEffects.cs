using UnityEngine;
using System.Collections.Generic;

public sealed partial class Defense {
    // Cosmetic history is separate from the six-tick attack window used by HeroMotion.
    internal struct Impact {
        public Vector2 point;
        public int skill,start,variant;
        public float elevation;
        public bool critical,broken,heavy;
    }
    internal readonly List<Impact> impacts=new List<Impact>(24);
    void RecordImpact(Mob target,int skill,bool critical){
        if(impacts.Count>=24)return;
        int count=0;
        for(int i=impacts.Count-1;i>=0;i--){
            var other=impacts[i];
            if(other.skill!=skill)continue;
            if(++count>=(skill==1?3:8))return;
            if(skill==2&&(other.point-target.pos).sqrMagnitude<24*24)return;
        }
        impacts.Add(new Impact{point=target.pos,skill=skill,start=tick,variant=count,
            elevation=target==elite||target==boss?25:target.xp==5?32:target.general?22:12,
            critical=critical,broken=target.broken>tick,
            heavy=target==elite||target==boss||target.general});
    }
}

public sealed partial class Game {
    // Decoded CC0 sequences use top-first scanlines. Invert V at draw time.
    Texture2D strikeFrames,frostFrames;
    bool classicFx;
    static Texture2D Sequence(string name,int width,int height,int count){
        var data=Resources.Load<TextAsset>(name);
        var bytes=data?data.bytes:null;
        if(bytes==null||bytes.Length!=width*height*4*count)throw new System.Exception("Invalid effect "+name);
        var texture=new Texture2D(width,height*count,TextureFormat.RGBA32,false){
            filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        texture.LoadRawTextureData(bytes);texture.Apply(false,true);
        return texture;
    }
    void SetupEffects(){
        classicFx=Flag("-classicFx");
        strikeFrames=Sequence("StormStrike",96,128,18);
        frostFrames=Sequence("FrostBurst",70,66,14);
    }
    static void Cel(Texture2D sheet,int count,int frame,Vector2 anchor,float x,float y,float scale,float alpha){
        float height=sheet.height/count;
        var rect=new Rect(anchor.x-x*scale,anchor.y-y*scale,sheet.width*scale,height*scale);
        var color=GUI.color;
        GUI.color=new Color(1,1,1,alpha);
        GUI.DrawTextureWithTexCoords(rect,sheet,new Rect(0,(frame+1f)/count,1,-1f/count));
        GUI.color=color;
    }
    // Peak at age zero, one weaker return stroke, then just the ground discharge.
    static readonly int[] StrikeKeys={2,2,3,4,5,6,7,10,11,12,13,14,15};
    void DrawImpacts(Defense g){
        foreach(var hit in g.impacts){
            int age=g.tick-hit.start;
            if(age<0||age>=StrikeKeys.Length)continue;
            if(!battle.TryGround(hit.point,g.cave,battle.Landing(hit.point,g.cave),out var p))continue;
            if(p.x< -70||p.x>1030||p.y< -30||p.y>720)continue;
            float k=Mathf.Clamp(battle.GroundScale(hit.point,g.cave),.55f,1.6f);
            float fade=1-age/13f;
            bool dense=g.impacts.Count>6;
            if(hit.skill==1){
                float light=age<2?.91f:age<4?.74f:age<7?.53f:.45f*fade+.26f;
                if(dense)light*=.82f;
                int key=StrikeKeys[age];
                if(age<4&&key!=4)key+=3*hit.variant;
                var hero=battle.Surface(g.hero,g.cave);
                bool overlap=Mathf.Abs(p.x-hero.x)<36&&p.y>hero.y&&p.y-hero.y<160*k;
                var saved=GUI.matrix;
                float turn=overlap?(p.x<hero.x?-25:25):hit.variant==1?-9:hit.variant==2?10:0;
                GUI.matrix=saved*Matrix4x4.TRS(p,Quaternion.Euler(0,0,turn),Vector3.one)*Matrix4x4.Translate(-p);
                Glow(p,32*k,new Color(.35f,.67f,1,.7f*light*fade));
                Cel(strikeFrames,18,key,p,38,111,(1.03f-.055f*hit.variant)*k,light);
                GUI.matrix=saved;
            }else if(hit.skill==2){
                Cel(frostFrames,14,age,p,35,33,k*(dense?.82f:1.06f),dense?.64f:.92f);
                if(age<6){
                    for(int j=-1;j<=1;j++){
                        var basePoint=p+new Vector2(j*6,-1)*k;
                        var peak=basePoint+new Vector2(j*5,-(j==0?20:12))*k*(1-age*.09f);
                        Line(basePoint,peak,3*k,new Color(.26f,.8f,1,.78f*fade));
                        Line(basePoint,peak,1*k,new Color(.86f,1,1,fade));
                    }
                }
            }
            // A sword reaches the target on the last flight tick; damage has already resolved.
            int elapsed=age-(hit.skill==0?5:0);
            if(elapsed<0||elapsed>5)continue;
            float t=elapsed/6f;
            var center=p-Vector2.up*k*hit.elevation;
            Color ink=hit.critical?Gold:hit.broken?new Color(1,.5f,.27f):hit.skill==2?Jade:Ivory;
            ink.a=(1-t)*(dense?.64f:1);
            if(elapsed<2)Glow(center,(hit.critical?24:14)*k,ink);
            int rays=hit.critical?7:hit.heavy?5:3;
            for(int i=0;i<rays;i++){
                float angle=i*6.283185f/rays+hit.point.x*.21f;
                var ray=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                var tip=center+k*(ray*(7+t*(hit.critical?29:18))+Vector2.up*(8*t*t-5*t));
                Line(tip-ray*k*(6-4*t),tip,hit.critical?2:1.4f,ink);
            }
        }
    }
}
