using UnityEngine;
using System.Collections;

public sealed partial class Game {
    // Sample the same LateUpdate path as play. Drive test ticks without advancing waves.
    IEnumerator ReviewHero(){
        ResetGame(false,false);SelectMenu(1);
        var backup=new Texture2D[HeroMotion.First];
        if(HeroMotion.Load(backup,true)!=backup){Debug.LogError("Missing frame accepted");reviewFailed=true;}
        actors.ExportHero();int seen=0;
        var directions=new[]{Vector2.right,Vector2.up,Vector2.left,Vector2.down}; // logical +Y is south
        string[] names={"east","south","west","north"};
        foreach(bool cave in new[]{false,true})
        for(int d=0;d<4;d++){
            var forward=directions[d];
            int offset=d*HeroMotion.Stride;
            run=new Defense(12);
            if(cave)run.Travel();
            facing=d*2;walking=false;
            string area=(cave?"cave-":"gate-")+names[d];
            for(int t=0;t<40;t+=10){
                run.tick=t;
                yield return new WaitForEndOfFrame();
                CheckHero(t/10,offset,ref seen);
                if(t==0)yield return Capture("hero-"+area+"-idle");
            }
            walking=true;
            for(int t=0;t<48;t+=3){
                run.tick=40+t;
                yield return new WaitForEndOfFrame();
                CheckHero(4+t/3%8,offset,ref seen);
                if(t==3)yield return Capture("hero-"+area+"-walk");
            }
            walking=false;
            run.tick=88;
            run.fx.Add((3,run.hero,run.hero+Vector2.left*60,94));
            run.fx.Add((6,run.hero,run.hero+Vector2.up*80,101));
            run.fx.Add((0,run.hero,run.hero,94));
            run.fx.Add((0,run.hero,run.hero+forward*90,94));
            for(int t=0;t<6;t++){
                run.tick=88+t;
                yield return new WaitForEndOfFrame();
                CheckHero(new[]{12,13,13,14,15,15}[t],offset,ref seen);
                if(t==1){run.fx.RemoveRange(0,3);yield return Capture("hero-"+area+"-cast");}
            }
            run.fx.Clear();run.tick=94;
            yield return new WaitForEndOfFrame();
            CheckHero(0,offset,ref seen);
            DashWithTrail(forward);
            for(int t=0;t<8;t++){
                run.tick=94+t;
                if(t==2)DashWithTrail(-forward);
                yield return new WaitForEndOfFrame();
                CheckHero(16+t/2,offset,ref seen);
                if(t==2){
                    yield return Capture("hero-"+area+"-dash");
                    yield return new WaitForEndOfFrame();
                    CheckHero(17,offset,ref seen);
                }
            }
            run.tick=102;
            yield return new WaitForEndOfFrame();
            CheckHero(0,offset,ref seen);
            // A real step must choose the primary attack. Moving must override the attack direction.
            run=new Defense(73);
            if(cave)run.Travel();
            run.Active.Add(new Defense.Mob(run.hero+forward*70,1000,0,1));
            run.Step(Vector2.zero);
            yield return new WaitForEndOfFrame();
            CheckHero(12,offset,ref seen);
            paused=true;
            AdvanceBattle(Vector2.right,.4f);
            yield return new WaitForEndOfFrame();
            CheckHero(12,offset,ref seen);
            paused=false;
            walking=true;facing=d*2;
            run.Step(forward);
            yield return new WaitForEndOfFrame();
            CheckHero(4,offset,ref seen);
            var diagonal=(forward+directions[(d+1)%4]).normalized;
            var from=run.hero;
            facing=Actors.Direction(diagonal);
            run.Step(diagonal);
            yield return new WaitForEndOfFrame();
            CheckHero(4,offset,ref seen);
            if(Vector2.Dot((run.hero-from).normalized,diagonal)<.999f){
                Debug.LogError("Diagonal movement constrained");reviewFailed=true;
            }
            facing=(d*2+4)%8;
            run.Step(-forward);
            yield return new WaitForEndOfFrame();
            if(actors.HeroFrame!=((d+2)%4)*HeroMotion.Stride+4){
                Debug.LogError("Turn failed");reviewFailed=true;
            }
            facing=d*2;
            run.Travel();walking=false;
            yield return new WaitForEndOfFrame();
            CheckHero(0,offset,ref seen);
            if(seen!=(1<<HeroMotion.Stride)-1)reviewFailed=true;
            Debug.Log($"Hero C {area} mask {seen:X}");seen=0;
        }
    }
    void CheckHero(int key,int offset,ref int seen){
        int expected=key+offset;
        if(actors.HeroFrame!=expected){
            Debug.LogError($"Hero C expected {expected}, found {actors.HeroFrame} at {run.tick}");
            reviewFailed=true;return;
        }
        seen|=1<<key;
        CheckFoot();
    }
}
