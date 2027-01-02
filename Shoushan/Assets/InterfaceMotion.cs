using UnityEngine;

public sealed partial class Game {
    // Cosmetic only. Input continues to use the fixed rectangles on every frame.
    Defense pageOwner;
    int offeredLevel=-1,shownRealm=-1,stamped=-1,tempered=-1;
    float openTime,sealTime,washTime,rewardTime,temperTime,noticeTime;
    string resultLabel;
    bool failedAction;
    void SyncMotion(){
        if(pageOwner==run)return;
        pageOwner=run;offeredLevel=shownRealm=stamped=tempered=-1;
        openTime=sealTime=washTime=rewardTime=temperTime=noticeTime=-100;
        resultLabel=null;
    }
    static float Progress(float start,float duration)=>Mathf.Clamp01((Time.unscaledTime-start)/duration);
    void ShowResult(string label,bool failed=false){
        SyncMotion();resultLabel=label;failedAction=failed;noticeTime=Time.unscaledTime;
    }
    void ForgeBlade(){
        if(run.Forge())ShowResult("淬锋  ·  "+run.forge+" 层");
        else ShowResult(run.forge>=Defense.ForgeMax?"淬锋已满阶":"灵石不足",true);
    }
    void EquipRelic(int i){
        int before=run.gear[i];
        run.Equip(i);
        if(run.gear[i]>before)ShowResult(Defense.GearNames[i]+"  +"+run.gear[i]);
    }
    void ResultMotion(){
        float t=Progress(noticeTime,.94f);
        if(resultLabel==null||t>=1)return;
        float y=89-9*Mathf.SmoothStep(0,1,t),a=Mathf.Min(1,(1-t)*4);
        var tint=failedAction?new Color(1,.62f,.45f,a):new Color(1,.86f,.56f,a);
        Box(389,y,182,30,new Color(.07f,.09f,.11f,.81f*a));
        Gem(new Vector2(398,y+15),6,tint);Gem(new Vector2(562,y+15),6,tint);
        Text(404,y-3,152,resultLabel,16,tint);
    }
    void LockOffer(int i){
        SyncMotion();
        int before=run.locked;run.Lock(i);
        if(before!=run.locked){stamped=run.locked;sealTime=Time.unscaledTime;}
    }
    void WashOffers(){
        SyncMotion();
        if(run.Wash())washTime=Time.unscaledTime;
    }
    void StartCards(Defense g){
        SyncMotion();
        if(offeredLevel==g.level)return;
        offeredLevel=g.level;openTime=Time.unscaledTime;
        stamped=-1;washTime=-100;
    }
    void CardMotion(int i,Rect card,bool locked){
        if(verifying)return;
        float enter=Progress(openTime+.035f*i,.21f);
        float wash=Progress(washTime,.38f);
        if(enter<1){
            float cover=card.width*.5f*(1-Mathf.SmoothStep(0,1,enter));
            var veil=new Color(.065f,.11f,.13f,.68f*(1-enter));
            Box(card.x,card.y,cover,card.height,veil);
            Box(card.xMax-cover,card.y,cover,card.height,veil);
            Box(card.x+cover,card.y,1,card.height,new Color(1,.82f,.45f,1-enter));
            Box(card.xMax-cover,card.y,1,card.height,new Color(1,.82f,.45f,1-enter));
        }
        if(!locked&&wash<1)Sweep(card,wash);
        float t=Progress(sealTime,.22f);
        if(locked&&i==stamped){
            float size=27+13*(1-t)*(1-t);
            var p=new Vector2(card.xMax-36,card.y+36);
            var saved=GUI.matrix;
            GUI.matrix=saved*Matrix4x4.TRS(p,Quaternion.Euler(0,0,-9),Vector3.one)*Matrix4x4.Translate(-p);
            Box(p.x-size/2,p.y-size/2,size,size,Seal);
            Box(p.x-size/2+2,p.y-size/2+2,size-4,size-4,Ivory);
            Box(p.x-size/2+3,p.y-size/2+3,size-6,size-6,Seal);
            Text(p.x-14,p.y-18,28,"锁",16,Ivory);
            GUI.matrix=saved;
        }
    }
    void Sweep(Rect rect,float t){
        float a=Mathf.Sin(Mathf.PI*t);
        float y=rect.y+Mathf.Lerp(5,rect.height-5,t);
        Box(rect.x+5,y-3,rect.width-10,7,new Color(1,.78f,.29f,.14f*a));
        Box(rect.x+5,y,rect.width-10,1.5f,new Color(1,.86f,.52f,.93f*a));
        Gem(new Vector2(rect.x+5,y),6,Gold);Gem(new Vector2(rect.xMax-5,y),6,Gold);
    }
    void RewardMotion(Defense g){
        SyncMotion();
        if(shownRealm!=g.realm){shownRealm=g.realm;rewardTime=Time.unscaledTime;}
        float t=Progress(rewardTime,.48f);
        if(t>=1||verifying)return;
        float length=190*Mathf.SmoothStep(0,1,t);
        var tone=new Color(.61f,.35f,.12f,1-t);
        Box(480-length,119,length*2,2,tone);
        Gem(new Vector2(480-length,119),8,tone);Gem(new Vector2(480+length,119),8,tone);
        for(int i=0;i<3;i++)Sweep(new Rect(63+284*i,188,266,190),t);
    }
}
