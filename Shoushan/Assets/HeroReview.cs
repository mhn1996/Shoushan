using UnityEngine;
using System.Collections;

public sealed partial class Game {
    // Sample the same LateUpdate path as play. Drive test ticks without advancing waves.
    IEnumerator ReviewHero(){
        ResetGame(false,false);SelectMenu(1);
        var backup=new Texture2D[HeroEast.First];
        if(HeroEast.Load(backup,true)!=backup){Debug.LogError("Missing frame accepted");reviewFailed=true;}
        actors.ExportEast();int seen=0;
        foreach(bool cave in new[]{false,true}){
            run=new Defense(12);
            if(cave)run.Travel();
            facing=0;walking=false;
            string area=cave?"cave":"gate";
            for(int t=0;t<40;t+=10){
                run.tick=t;
                yield return new WaitForEndOfFrame();
                CheckEast(t/10,ref seen);
                if(t==0)yield return Capture("hero-"+area+"-idle");
            }
            walking=true;
            for(int t=0;t<48;t+=3){
                run.tick=40+t;
                yield return new WaitForEndOfFrame();
                CheckEast(4+t/3%8,ref seen);
                if(t==3)yield return Capture("hero-"+area+"-walk");
            }
            walking=false;
            run.tick=88;
            run.fx.Add((3,run.hero,run.hero+Vector2.left*60,94));
            run.fx.Add((6,run.hero,run.hero+Vector2.up*80,101));
            run.fx.Add((0,run.hero,run.hero,94));
            run.fx.Add((0,run.hero,run.hero+Vector2.right*90,94));
            for(int t=0;t<6;t++){
                run.tick=88+t;
                yield return new WaitForEndOfFrame();
                CheckEast(new[]{12,13,13,14,15,15}[t],ref seen);
                if(t==1){run.fx.RemoveRange(0,3);yield return Capture("hero-"+area+"-cast");}
            }
            run.fx.Clear();run.tick=94;
            yield return new WaitForEndOfFrame();
            CheckEast(0,ref seen);
            DashWithTrail(Vector2.right);
            for(int t=0;t<8;t++){
                run.tick=94+t;
                if(t==2)DashWithTrail(Vector2.left);
                yield return new WaitForEndOfFrame();
                CheckEast(16+t/2,ref seen);
                if(t==2){
                    yield return Capture("hero-"+area+"-dash");
                    yield return new WaitForEndOfFrame();
                    CheckEast(17,ref seen);
                }
            }
            run.tick=102;
            yield return new WaitForEndOfFrame();
            CheckEast(0,ref seen);
            // A real step must choose the primary attack. A non-east move exits the study.
            run=new Defense(73);
            if(cave)run.Travel();
            run.Active.Add(new Defense.Mob(run.hero+Vector2.right*70,1000,0,1));
            run.Step(Vector2.zero);
            yield return new WaitForEndOfFrame();
            CheckEast(12,ref seen);
            paused=true;
            AdvanceBattle(Vector2.right,.4f);
            yield return new WaitForEndOfFrame();
            CheckEast(12,ref seen);
            paused=false;
            walking=true;facing=4;
            run.Step(Vector2.left);
            yield return new WaitForEndOfFrame();
            if(actors.EastFrame!=-1){Debug.LogError("Hero C direction leak");reviewFailed=true;}
            facing=0;run.Step(Vector2.right);
            yield return new WaitForEndOfFrame();
            CheckEast(4,ref seen);
            run.Travel();walking=false;
            yield return new WaitForEndOfFrame();
            CheckEast(0,ref seen);
            if(seen!=(1<<HeroEast.Count)-1)reviewFailed=true;
            Debug.Log($"Hero C {area} mask {seen:X}");seen=0;
        }
    }
    void CheckEast(int expected,ref int seen){
        if(actors.EastFrame!=expected){
            Debug.LogError($"Hero C expected {expected}, found {actors.EastFrame} at {run.tick}");
            reviewFailed=true;return;
        }
        seen|=1<<expected;
        CheckFoot();
    }
}
