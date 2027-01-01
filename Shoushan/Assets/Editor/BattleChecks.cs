using UnityEngine;

// Independent projection round trips. No scene load or edits.
public static class BattleChecks {
    public static void Run(){
        var eye=new GameObject("Projection check",typeof(Camera)).GetComponent<Camera>();
        try{
            eye.aspect=16f/9;eye.orthographicSize=540f/64;eye.fieldOfView=22;
            var p=eye.gameObject.AddComponent<BattleProjection>();p.Attach(eye);
            float worst=0;int count=0;
            foreach(bool flat in new[]{true,false})
            foreach(bool cave in new[]{true,false})
            foreach(float y in new[]{103,245,350,442,695,980,1080})
            foreach(float x in new[]{35,440,480,515,925}){
                var q=new Vector2(x,y);
                float h=p.Landing(q,cave);
                eye.orthographic=flat;
                eye.transform.rotation=Quaternion.Euler(flat?45:34,0,0);
                var pivot=Vector3.right*(cave?60:0);
                if(!flat)pivot+=Vector3.back*(1.45f+Mathf.Max(0,y-348)*BattleProjection.Pixel);
                eye.transform.position=pivot-eye.transform.forward*(flat?55:38);
                var world=p.Ground(q,cave,h);
                if(!p.TryView(world,out var vp)||!p.TryRayHit(vp,h,cave,out var back))
                    throw new System.Exception("Missing projection "+q);
                float error=Vector2.Distance(q,back);
                if(flat)error=Mathf.Max(error,Vector2.Distance(p.Surface(q,cave),new Vector2(x,y-h)));
                if(!(error<.05f))throw new System.Exception($"Projection {q} error {error}");
                worst=Mathf.Max(worst,error);count++;
            }
            Debug.Log($"Projection PASS {count} worst {worst:F5}");
        }finally{Object.DestroyImmediate(eye.gameObject);}
    }
}
