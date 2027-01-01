using UnityEngine;
using System.Collections;
// Verification-only state capture, no writes into Defense. Use -review.
public sealed partial class Game {
    IEnumerator Review(){
        ResetGame(false,false);SelectMenu(1);
        yield return null;yield return Capture("review-gate");
        inspect=true;View(22,32);yield return Capture("review-side");inspect=false;View(0,34);
        yield return DepthCapture("gate");
        battle.debug=true;yield return null;yield return Capture("marks");
        battle.debug=false;

        var keep=run;
        run=new Defense(12);run.Travel();run.large=true;
        run.essence=run.Cost;
        run.Challenge();
        for(int i=0;i<42;i++)run.Step(Vector2.zero);
        if(!run.Warning){Debug.LogError("No trial warning");reviewFailed=true;}
        yield return null;yield return Capture("flat-rings");
        yield return DepthCapture("cave");
        run=new Defense(12);run.Travel();
        foreach(int x in new[]{35,925})foreach(int y in new[]{103,442}){
            run.hero=new Vector2(x,y);
            yield return null;yield return Capture("corner-"+x+"-"+y);
            CheckFoot();
        }
        run=new Defense(12);
        run.hero=new Vector2(390,748);run.tick=75*30-1;run.Step(Vector2.zero);
        yield return null;yield return Capture("backCircle");CheckFoot();
        run.hero=Ridge.Spawn;
        yield return null;yield return Capture("south");
        CheckFoot();
        run=new Defense(12);
        run.hero=new Vector2(480,770);run.tick=run.Finale*30-1;run.wave=3;
        for(int i=0;i<73;i++)run.Step(Vector2.zero);
        if(run.boss==null||run.strikeTick-run.tick>30||run.strikeTick<=run.tick){
            Debug.LogError("No boss warning");reviewFailed=true;
        }
        yield return null;yield return Capture("bossWarning");
        CheckFoot();
        run=keep;ResetGame(false,false);MenuPage(Page.Title);
    }
    bool reviewFailed;
    void CheckFoot(){
        var q=run.hero;
        var h=battle.Landing(q,run.cave);
        var point=battle.Surface(q,run.cave);
        actors.LastSole(run,out var sole);
        float error=Vector2.Distance(point,sole);
        var v=new Vector2(point.x/960,1-point.y/540);
        if(!battle.TryRayHit(v,h,run.cave,out var back)||Vector2.Distance(q,back)>.05f||
            error>.25f||point.x<40||point.x>920||point.y<90||point.y>460||(run.cave&&point.y<190))
            {Debug.LogError($"Foot mismatch {q} at {point} sole {sole} inverse {back}");reviewFailed=true;}
        Debug.Log($"Foot {q} at {point} error {error:F4} inverse {Vector2.Distance(q,back):F4}");
    }
}
