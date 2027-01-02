using UnityEngine;
using System.Collections.Generic;

// 批量生成世界空间立片。先画地面投影，再按脚下位置从远到近绘制。
public sealed class Actors : MonoBehaviour {
    readonly List<Vector3> points=new List<Vector3>(),uv=new List<Vector3>(),feet=new List<Vector3>();
    readonly List<int> tris=new List<int>();
    readonly List<Defense.Mob> visible=new List<Defense.Mob>();
    readonly Mesh mesh=new Mesh();
    Texture2D[] frames=new Texture2D[HeroMotion.First];
    HeroMotion motion;
    internal int HeroFrame {get;private set;}=-1;
    int trailTick;
    Texture2D atlas;
    Material mat;
    Rect[] rects;
    void Awake(){
        for(int i=0;i<20;i++)frames[i]=SwordImmortal.Make(i/4,i%4);
        for(int i=0;i<3;i++)frames[20+i]=InkSprites.Make(false,i);
        LoadMovement("ghost_ember",23);
        LoadMovement("bat_night",47);
        LoadMovement("stag_beetle_amethyst",71,true);
        LoadMovement("rhino_beetle_mahogany",119);
        LoadMovement("goblin_archer_dusk",143,true);
        LoadMovement("ghost_shade",191);
        LoadMovement("stag_beetle_emerald",215,true);
        LoadMovement("ghost_bog",263,true);
        LoadMovement("slime_acid",311);
        LoadMovement("slime_grape",335);
        LoadMovement("slime_honey",359);
        if(HeroMotion.Enabled)frames=HeroMotion.Load(frames);
        atlas=new Texture2D(2048,2048,TextureFormat.RGBA32,false);
        rects=atlas.PackTextures(frames,2,2048);
        if(frames.Length>HeroMotion.First){
            bool exact=true;
            for(int i=0;i<frames.Length;i++)
                exact &= Mathf.RoundToInt(rects[i].width*atlas.width)==frames[i].width &&
                         Mathf.RoundToInt(rects[i].height*atlas.height)==frames[i].height;
            if(exact){
                motion=new HeroMotion();
                Debug.Log($"Hero C cardinal active 80/80, lossless atlas {atlas.width}x{atlas.height}");
            }else{
                Debug.LogWarning("Hero C atlas scaled, using SwordImmortal");
                for(int i=HeroMotion.First;i<frames.Length;i++)Destroy(frames[i]);
                System.Array.Resize(ref frames,HeroMotion.First);
                rects=atlas.PackTextures(frames,2,2048);
            }
        }
        atlas.filterMode=FilterMode.Point;
        atlas.wrapMode=TextureWrapMode.Clamp;
        mat=new Material(Resources.Load<Shader>("Actors")){mainTexture=atlas};
        mesh.MarkDynamic();
        gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
    }
    // Cole Foster, Monster Anim Pack 1.1.0 (CC0). See references/ArtInbox/MonsterAnim-LICENSE.txt.
    void LoadMovement(string name,int start,bool attack=false){
        var sheet=new Texture2D(2,2);
        if(!sheet.LoadImage(Resources.Load<TextAsset>(name).bytes)||sheet.width!=448||sheet.height!=1280)
            throw new System.Exception("Invalid monster sheet "+name);
        for(int row=0;row<(attack?2:1);row++)
        for(int d=0;d<4;d++)for(int i=0;i<6;i++){
            var frame=new Texture2D(64,64,TextureFormat.RGBA32,false);
            frame.SetPixels(sheet.GetPixels(i*64,(18-d*5-row)*64,64,64));frame.Apply();
            frames[start+24*row+d*6+i]=frame;
        }
        Destroy(sheet);
    }
    void OnDestroy(){
        foreach(var tex in frames)Destroy(tex);
        Destroy(mesh);Destroy(mat);Destroy(atlas);
    }
    void Quad(Vector3 p,Vector3 across,Vector3 up,Rect rect,Vector3 foot,int kind){
        int n=points.Count;
        points.Add(p);points.Add(p+across);points.Add(p+across+up);points.Add(p+up);
        uv.Add(new Vector3(rect.xMin,rect.yMin,kind));uv.Add(new Vector3(rect.xMax,rect.yMin,kind));
        uv.Add(new Vector3(rect.xMax,rect.yMax,kind));uv.Add(new Vector3(rect.xMin,rect.yMax,kind));
        for(int i=0;i<4;i++)feet.Add(foot);
        tris.Add(n);tris.Add(n+1);tris.Add(n+2);tris.Add(n);tris.Add(n+2);tris.Add(n+3);
    }
    Defense trailOwner;
    Vector2 trailStart,trailEnd;
    int trailEndTick;
    bool trailCave;
    public void StartTrail(Defense g,Vector2 start){
        trailOwner=g;trailTick=g.tick;trailStart=start;trailEnd=g.hero;trailCave=g.cave;trailEndTick=g.tick+8;
    }
    BattleProjection projection;
    Vector3 lastFoot;
    public void Attach(BattleProjection p){if(!p)throw new System.Exception("Projection missing");projection=p;}
    public void LastSole(Defense g,out Vector2 screen){
        screen=Vector2.zero;if(!projection)return;
        if(!projection.TryScreen(lastFoot,out screen))screen=Vector2.zero;
    }
    void Draw(Vector2 q,int frame,float size,float hop,bool flip,bool shadow,bool cave,int kind=0){
        bool study=frame>=HeroMotion.First,hero=study||frame<20;
        float inset=study?5*size/32:frame>=23?4*size/32:0;
        float w=frames[frame].width*size/32*(flip?-1:1),h=frames[frame].height*size/32;
        var ground=projection.Ground(q,cave,projection.Landing(q,cave));
        var foot=new Vector3(q.x,q.y,cave?1:0);
        Vector3 across=Vector3.right*w;
        if(shadow){
            ground.y+=.018f;
            Quad(ground-across*(hero?.28f:.42f)+Vector3.forward*.22f,across*(hero?.56f:.84f),Vector3.back*.44f,new Rect(0,0,1,1),foot,2);
            var slope=new Vector3(.55f,0,-.49f);
            Quad(ground-across*.5f-slope*(study?inset:0),across,slope*h,rects[frame],foot,1);
        }else{
            var eye=projection.Eye;
            // Move the entire billboard along the eye rays so screen size and sole stay fixed.
            const float k=.85f;
            ground=Vector3.Lerp(eye.position,ground,k);

            across=eye.right*w*k;
            Quad(ground-across*.5f+eye.up*(k*(hop/32-inset)),across,eye.up*(h*k),rects[frame],foot,kind);
            if(hero&&kind==0)lastFoot=(points[points.Count-4]+points[points.Count-3])*.5f+eye.up*(k*inset);
        }
    }
    static readonly int[] Views={0,1,2,1,0,3,4,3};
    public static int Direction(Vector2 dir)=>Mathf.RoundToInt(Mathf.Atan2(dir.y,dir.x)*4/Mathf.PI)&7;
    static bool Mirror(int d)=>d>=3&&d<=5;
    internal void ExportHero(string filename="hero-cardinal-frames"){
        if(motion==null)return;
        var sheet=new Texture2D(8*HeroMotion.W,16*HeroMotion.H,TextureFormat.RGBA32,false);
        sheet.SetPixels32(new Color32[sheet.width*sheet.height]);
        int slot=HeroMotion.First;
        for(int row=0;row<16;row++)
            for(int col=0;col<HeroMotion.Lengths[row%4];col++)
                sheet.SetPixels(col*HeroMotion.W,(15-row)*HeroMotion.H,HeroMotion.W,HeroMotion.H,frames[slot++].GetPixels());
        sheet.Apply();Game.Preview(sheet,filename);Destroy(sheet);
    }
    public void ExportDirections(){
        if(motion!=null){ExportHero("directions");return;}
        var sheet=new Texture2D(8*SwordImmortal.W,4*SwordImmortal.H,TextureFormat.RGBA32,false);
        for(int y=0;y<sheet.height;y++)for(int x=0;x<sheet.width;x++){
            int d=x/SwordImmortal.W,pose=3-y/SwordImmortal.H,u=x%SwordImmortal.W,v=y%SwordImmortal.H;
            var f=frames[4*Views[d]+pose];
            Color c=u>=0&&u<f.width&&v>=0&&v<f.height?f.GetPixel(Mirror(d)?f.width-1-u:u,v):Color.clear;
            sheet.SetPixel(x,y,c.a>0?c:new Color(.19f,.28f,.33f));
        }
        sheet.Apply();
        Game.Preview(sheet,"directions");
        Destroy(sheet);
    }
    public void Render(Defense g,bool walking,int facing,bool feedback=true){
        points.Clear();uv.Clear();feet.Clear();tris.Clear();visible.Clear();
        foreach(var m in g.Active){
            if(m.entry>g.tick)continue;
            if(!projection.TryScreen(projection.Ground(m.pos,g.cave,projection.Landing(m.pos,g.cave)),out var mark))continue;
            float margin=m==g.boss?126:m.general||m.xp==5?82:56;
            if(mark.x<-margin||mark.x>960+margin||mark.y<-margin||mark.y>540+margin)continue;
            visible.Add(m);
        }
        visible.Sort((a,b)=>a.pos.y.CompareTo(b.pos.y));
        int phase=g.tick/4%4;
        if(trailOwner!=g||trailCave!=g.cave||trailEndTick<=g.tick||trailTick>g.tick)trailOwner=null;
        if(motion!=null){
            HeroFrame=motion.Sample(g,walking,facing,Direction(trailEnd-trailStart),trailOwner==null?0:trailEndTick-g.tick);
            facing=motion.Facing;
        }
        bool casting=g.fx.Count>0;
        int pose=casting?3:!walking?0:phase==1?1:phase==3?2:0;
        if(motion==null&&!walking&&casting){
            var shot=g.fx[0];
            if(shot.to!=shot.from)facing=Direction(shot.to-shot.from);
        }
        for(int pass=0;pass<2;pass++){
            foreach(var m in visible){
                int age=g.tick-m.hitTick;
                bool struck=feedback&&pass==1&&age>=0&&age<5;
                int flash=struck&&age<3?(m.criticalTick==m.hitTick?8:m.broken>g.tick?7:6):0;
                float recoil=struck?(age<2?2:1)*(m==g.boss||m==g.elite?.4f:1):0;
                if(m.general||m==g.boss&&g.campaign){
                    int row=m.archer?143:m.general?119:191;
                    int phaseIndex=g.tick/4%6;
                    if(m.archer&&m.fire>0&&m.fire-g.tick<=18){
                        row=167;
                        phaseIndex=(18+g.tick-m.fire)/3;
                    }
                    Draw(m.pos,row+18+phaseIndex,m.general?1.24f:g.Enraged?2.1f:1.85f,recoil,false,pass==0,false,flash);
                    continue;
                }
                if(m==g.elite||m.spirit||m.xp==5||m.gem>=0){
                    bool winding=m==g.elite&&(g.Warning||g.tick<g.impactUntil);
                    Vector2 delta=(winding?g.slam:g.hero)-m.pos;
                    int d=Mathf.Abs(delta.x)>Mathf.Abs(delta.y)?(delta.x<0?1:2):(delta.y<0?3:0);
                    int frame=(m.gem>=0?311+m.gem*24:m==g.elite?71:m.spirit?23:47)+6*d+(g.tick/3+m.column)%6;
                    if(winding){
                        int attackPose=g.Warning?Mathf.Clamp((30+g.tick-g.slamTick)/10,0,2):3+(9+g.tick-g.impactUntil)/3;
                        frame=95+6*d+attackPose;
                    }
                    if(m==g.elite&&g.hidden)frame+=263-71;
                    else if(m==g.elite&&g.realm>=3)frame+=215-71;
                    Draw(m.pos,frame,m.gem>=0?.8f+m.gem*.21f:m==g.elite?1.6f+.2f*g.realm:m.spirit?.62f:.87f,recoil,false,pass==0,g.cave,flash);
                    continue;
                }
                int gait=(g.tick/4+m.entry/3+m.xp)%4;
                Draw(m.pos,gait==1?21:gait==3?22:20,m==g.boss?3.6f:m.xp==5?2.1f:1.4f,gait%2*2+recoil,false,pass==0,g.cave,flash);
            }
            if(pass==1&&feedback&&motion!=null){
                foreach(var shot in g.fx){
                    if(shot.skill!=6||shot.until<=g.tick)continue;
                    int side=HeroMotion.Cardinal(Direction(shot.to-shot.from),motion.Facing);
                    int frame=HeroMotion.First+side/2*HeroMotion.Stride+HeroMotion.Cast+1;
                    int strength=shot.until-g.tick;
                    Draw(shot.from,frame,SwordImmortal.Scale,0,false,false,g.cave,strength>8?5:strength>4?4:3);
                }
            }
            if(pass==1&&trailOwner!=null){
                int d=Direction(trailEnd-trailStart);
                for(int i=0;i<3;i++){
                    if(trailEndTick-g.tick<=2*(2-i))continue;
                    int echo=motion!=null?HeroMotion.First+motion.Facing/2*HeroMotion.Stride+HeroMotion.Dash+i:4*Views[d]+1;
                    Draw(Vector2.Lerp(trailStart,trailEnd,i/3f),echo,SwordImmortal.Scale,0,motion==null&&Mirror(d),false,g.cave,3+i);
                }
            }
            Draw(g.hero,HeroFrame>=0?HeroMotion.First+HeroFrame:4*Views[facing]+pose,SwordImmortal.Scale,0,motion==null&&Mirror(facing),pass==0,g.cave);
        }
        mesh.Clear();mesh.SetVertices(points);mesh.SetUVs(0,uv);mesh.SetUVs(1,feet);mesh.SetTriangles(tris,0);
    }
}
