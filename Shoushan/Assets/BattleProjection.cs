
using UnityEngine;

// Logical X east / Y south, gameplay pixels. The two diverging views share this camera
// and the actor pass; only visual code consumes it. Gameplay stays in Defense/Ridge.
public sealed class BattleProjection : MonoBehaviour {
    Camera eye;
    public const float Pixel=1.414214f/32;
    public Transform Eye=>eye.transform;
    public bool debug;
    public void Attach(Camera camera){eye=camera;}
    public Vector3 Ground(Vector2 q,bool cave,float h=0){
        // This is the undeformed terrain plane. Actors shift sprites toward the lens separately.
        return new Vector3((q.x-480)*1f/32f+(cave?60f:0),h*Pixel, (270f-q.y)*Pixel);
    }
    public float Landing(Vector2 q,bool cave){
        if(cave)return 0;
        // Match the eight faces of CourtBuilder.Ring, including the compressed map Y axis.
        Vector2 d=q-Defense.Home;
        float x=Mathf.Abs(d.x), y=Mathf.Abs(d.y)*1.414214f;
        float r=Mathf.Max(Mathf.Max(x,y),(x+y)*.707107f)/.9238795f;
        return r<43?13:r<46?12:r<77?11:r<80?10:r<91?9:r<95?8:r<99?5:0;
    }
    public bool TryView(Vector3 world,out Vector2 viewport){
        Vector3 v=eye.WorldToViewportPoint(world);
        viewport=new Vector2(v.x,v.y);
        return v.z>eye.nearClipPlane;
    }
    public bool TryScreen(Vector3 world,out Vector2 p){
        bool ok=TryView(world,out var v);p=new Vector2(v.x*960,(1-v.y)*540);return ok;
    }
    public bool TryGround(Vector2 q,bool cave,float height,out Vector2 screen){
        return TryScreen(Ground(q,cave,height),out screen);
    }
    public Vector2 Surface(Vector2 q,bool cave){return TryGround(q,cave,Landing(q,cave),out var p)?p:Vector2.zero;}
    public bool TryRayHit(Vector2 viewport,float height,bool cave,out Vector2 q){
        var ray=eye.ViewportPointToRay(new Vector3(viewport.x,viewport.y,0));
        if(Mathf.Abs(ray.direction.y)<1e-5f){q=Vector2.zero;return false;}
        float t=(height*Pixel-ray.origin.y)/ray.direction.y;
        if(t<=0){q=Vector2.zero;return false;}
        Vector3 p=ray.GetPoint(t);
        q=new Vector2(480+(p.x-(cave?60:0))*32,270-p.z/Pixel);
        return true;
    }
    public float GroundScale(Vector2 q,bool cave){
        float depth=Vector3.Dot(Ground(q,cave,Landing(q,cave))-Eye.position,Eye.forward);
        return 270f/(32*Mathf.Max(eye.nearClipPlane,depth)*Mathf.Tan(eye.fieldOfView*Mathf.Deg2Rad*.5f));
    }
}
