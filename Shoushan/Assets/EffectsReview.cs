using UnityEngine;
using System.Collections;

public sealed partial class Game {
    void ExpectFx(bool ok,string reason){
        if(ok)return;
        Debug.LogError("FX check failed "+reason);
        reviewFailed=true;
    }
    void FxRoom(bool cave,int count){
        run=new Defense(51);
        if(cave)run.Travel();
        run.ranks[0]=0;run.ranks[1]=1;
        for(int i=0;i<count;i++){
            float angle=i*Mathf.PI*2/count;
            var offset=count<=3?new Vector2(i==0?0:i==1?-93:93,i==0?104:63):
                new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*114;
            run.Active.Add(new Defense.Mob(run.hero+offset,240,0,5){column=i});
        }
        // Keep automatic training spawns out of the isolated target test.
        if(cave)while(run.room.Count<6)run.room.Add(new Defense.Mob(run.hero,1,0,0){entry=500});
    }
    IEnumerator ReviewEffects(){
        ResetGame(false,false);SelectMenu(1);
        foreach(bool cave in new[]{false,true})foreach(int count in new[]{1,3}){
            FxRoom(cave,count);
            string key="fx-"+(cave?"cave":"gate")+count;
            yield return null;yield return Capture(key+"-before");
            run.Step(Vector2.zero);
            ExpectFx(run.impacts.Count==count&&run.fx.Count==count,"strike count");
            for(int i=0;i<count;i++)ExpectFx(Mathf.Abs(run.Active[i].hp-212.8f)<.01f,"damage");
            paused=true;AdvanceBattle(Vector2.zero,.5f);paused=false;
            ExpectFx(run.tick==1&&run.impacts.Count==count,"pause");
            for(int age=0;age<=13;age++){
                if(age>0)run.Step(Vector2.zero);
                if(age==7)ExpectFx(run.fx.Count==0&&run.impacts.Count==count,"afterglow");
                if(age==0||age==8||(!cave&&count==3&&Flag("-fxClip"))){
                    yield return null;yield return Capture(key+"-"+age);
                }
            }
            ExpectFx(run.impacts.Count==0,"expiry");
        }
        // Same tick, different skills: a critical must not leak to the next skill.
        bool found=false;
        for(int seed=1;seed<=100&&!found;seed++){
            run=new Defense(seed);
            run.ranks[1]=1;run.mods[0].Add(4);run.mods[1].Add(2);
            run.field.Add(new Defense.Mob(run.hero+Vector2.right*104,400,0,1));
            run.Step(Vector2.zero);
            found=run.impacts[0].critical;
            ExpectFx(!run.impacts[1].critical&&run.impacts[1].broken,"independent hit flags");
        }
        ExpectFx(found,"critical sample");
        yield return null;yield return Capture("fx-critical");
        FxRoom(true,15);run.ranks[0]=run.ranks[2]=1;
        run.Step(Vector2.zero);
        ExpectFx(run.fx.Count==19&&run.impacts.Count==12,"dense cap");
        yield return null;yield return Capture("fx-crowd");
        foreach(bool old in new[]{true,false}){
            classicFx=old;
            var samples=new float[60];
            for(int i=-12;i<samples.Length;i++){
                yield return null;
                if(i>=0)samples[i]=Time.unscaledDeltaTime*1000;
            }
            System.Array.Sort(samples);
            Debug.Log($"FX sample legacy={old} n=60 median={samples[30]:F2}ms p95={samples[56]:F2}ms");
        }
        run.Travel();
        ExpectFx(run.impacts.Count==0&&run.fx.Count==0,"travel");
        FxRoom(false,3);
        run.boss=run.field[0];run.strikeTick=31;
        run.Step(Vector2.zero);
        yield return null;yield return Capture("fx-warning");
        run=new Defense(42);run.Travel();run.essence=run.Cost;
        run.Challenge();run.ranks[0]=0;
        for(int i=0;i<34;i++)run.Step(Vector2.zero);
        run.ranks[1]=1;run.Step(Vector2.zero);
        ExpectFx(run.Warning&&run.impacts.Count==1,"elite warning");
        yield return null;yield return Capture("fx-elite");
        run.elite.hp=1;run.ranks[0]=1;run.Step(Vector2.zero);
        ExpectFx(run.reward&&run.realm==1,"breakthrough");
        yield return null;yield return Capture("fx-reward");
        EquipRelic(0);
        ExpectFx(!run.reward&&run.gear[0]==1,"equip");
        for(int i=0;i<3;i++){
            run=new Defense(81,true){art=i};run.ranks[0]=0;
            run.field.Add(new Defense.Mob(run.hero+new Vector2(108,53),800,0,1));
            run.RequestArt();
            for(int n=0;n<5;n++)run.Step(Vector2.zero);
            ExpectFx(run.fx.Count==(i==2?4:1),"art");
            yield return null;yield return Capture("fx-art"+i);
        }
        run=new Defense(68){xp=20,stones=Defense.WashCost};run.Step(Vector2.zero);
        ExpectFx(run.pick,"offer");
        yield return null;yield return Capture("fx-open");
        LockOffer(1);int kept=run.offers[1][0];
        WashOffers();
        float paidAt=washTime;
        yield return new WaitForSecondsRealtime(.16f);
        yield return Capture("fx-wash");
        WashOffers();
        ExpectFx(run.offers[1][0]==kept&&run.stones==0&&run.tick==1&&washTime==paidAt,"locked wash");
        run=new Defense(23,true){stones=30};run.stock[0,0,0]=1;run.Wear(0,0);
        slot=0;inventory=true;ApplyWorkshop(1);
        ExpectFx(run.temper[0]==1&&run.stones==0&&tempered==0,"temper");
        yield return new WaitForSecondsRealtime(.12f);
        yield return Capture("fx-temper");
        ApplyWorkshop(1);
        ExpectFx(tempered==-1&&run.temper[0]==1,"failed temper");
        inventory=false;ForgeBlade();ExpectFx(failedAction,"forge denied");
        run.stones=run.ForgeCost;ForgeBlade();
        ExpectFx(!failedAction&&run.forge==1&&run.stones==0,"forge");
        yield return null;yield return Capture("fx-forge");
        // High-pressure return to the main road. Use actual wave spawning and movement.
        run=new Defense(23,true){tick=85*30-1,hero=Ridge.Spawn+Vector2.down*110};
        run.ranks[1]=run.ranks[2]=1;run.Step(Vector2.zero);
        ExpectFx(run.wave==1&&run.impacts.Count>0,"wave");
        yield return null;yield return Capture("fx-wave");
    }
}
