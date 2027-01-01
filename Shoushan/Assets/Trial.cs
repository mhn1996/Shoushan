using UnityEngine;
using System.Collections.Generic;

// 复现 M0 的三路、36 只妖兽与单目标飞剑，供 Windows 验收。
public sealed class Trial {
    public readonly List<Vector2> mobs = new List<Vector2>();
    public Vector2 hero = new Vector2(480,310), aim;
    public static readonly Vector2 Home = new Vector2(480,428);
    public int hp = 8, kills, spawned;
    public float time, shot;
    public bool Done => hp <= 0 || (spawned == 36 && mobs.Count == 0);
    static readonly int[] lanes = {140,820,480,235,725,480};
    public void Step(Vector2 dir) {
        const float dt = 1f/60;
        time += dt;
        hero += dir.normalized * (235*dt);
        hero.x = Mathf.Clamp(hero.x,44,916);
        hero.y = Mathf.Clamp(hero.y,85,451);
        if (spawned < 36 && time >= spawned/12*11 + spawned%12*.63f)
            mobs.Add(new Vector2(lanes[spawned++%6],73));
        shot -= dt;
        for (int i=mobs.Count-1;i>=0;i--) {
            mobs[i] = Vector2.MoveTowards(mobs[i],Home,dt*(62+8*Mathf.Min(2,(int)(time/11))));
            if (Vector2.Distance(mobs[i],Home)<31) {
                mobs.RemoveAt(i);
                if (--hp==0) return;
            }
        }
        if (shot>0) return;
        float range=152;
        int target=-1;
        for(int i=0;i<mobs.Count;i++){
            float d=Vector2.Distance(hero,mobs[i]);
            if(d<range){ range=d; target=i; }
        }
        if(target<0) return;
        aim=mobs[target];
        mobs.RemoveAt(target);
        kills++;
        shot=.79f;
    }

    public static void Verify(){
        foreach(var dir in new[]{Vector2.zero,Vector2.left}){
            var t=new Trial();
            for(int i=0;i<3000 && !t.Done;i++) t.Step(dir);
            Debug.Log($"M0 hp={t.hp} kills={t.kills}");
            if(!t.Done || (t.hp>0)!=(dir==Vector2.zero)) throw new System.Exception("M0 failed");
        }
        Debug.Log("Unity M0 PASS");
    }
}