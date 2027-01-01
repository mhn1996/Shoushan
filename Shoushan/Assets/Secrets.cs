using UnityEngine;

public sealed partial class Defense {
    public static readonly string[] Arts={"镇妖钟","破岳掌","照影术"};
    public static readonly Vector2[] Seals={new Vector2(375,452),new Vector2(553,677),new Vector2(407,924)};
    public int art,artReady,plates,strings,seals,sealEnd,msgEnd;
    public bool relic,hidden,vanquished;
    public string message="";
    public int ArtBonus=>(relic?50:0)+plates*6+strings*6+strength[5]*5;
    public bool Seeking=>sealEnd>tick&&seals<3;
    public bool CanFuse=>campaign&&!relic&&seals==3&&plates>=2&&strings>=2;
    public bool Hollow=>hidden&&hollow;
    bool hollow;
    int pending=-1;
    public void Announce(string msg){message=msg;msgEnd=tick+95;}
    public bool Fuse(){
        if(!CanFuse||Paused||!Pay(280))return false;
        plates-=2;strings-=2;relic=true;
        Announce("山河印已成 · 入洞按 H 挑战幽篁君");
        return true;
    }
    public bool Venture(){
        if(!campaign||Paused||elite!=null||vanquished)return false;
        if(relic){
            if(!cave){Announce("按 T 入洞，再按 H 揭印");return false;}
            ResetRoom();hidden=true;hollow=false;
            hero=Center;retryUntil=impactUntil=0;
            elite=new Mob(Center+Vector2.right*145,11500,43,0);
            room.Add(elite);deadline=tick+900;slamTick=tick+66;
            return true;
        }
        if(seals==3){Announce("按 J 查看山河印合成条件");return false;}
        if(wave==0||cave){Announce("首波来袭后，在山门按 H 开始寻印");return false;}
        if(Seeking)return false;
        seals=0;sealEnd=tick+450;
        return true;
    }
    void TrackSeals(){
        if(sealEnd==0)return;
        if(tick>=sealEnd||cave){
            seals=sealEnd=0;
            Announce("寻印中断 · 回到山门按 H 重试");
            return;
        }
        if(Vector2.Distance(hero,Seals[seals])>36)return;
        if(++seals==3){
            sealEnd=0;stones+=80;
            Announce("三印归一 · 获得 80 灵石，按 J 查配方");
        }
    }
    public void RequestArt(){
        if(campaign&&!Paused&&tick>=artReady)pending=art;
    }
    void UseArt(){
        if(pending<0)return;
        int skill=pending;pending=-1;
        float radius=skill==0?245:skill==1?164:290;
        targets.Clear();
        foreach(var m in Active)if(m.entry<=tick&&Vector2.Distance(hero,m.pos)<=radius)targets.Add(m);
        if(targets.Count==0){Announce("附近无目标 · 未消耗招式");return;}
        float power=(20+level*8)*(1+ArtBonus*.01f);
        if(skill==2){
            // 分身各自结算一次，优先命中生命最高的敌人，不触发词条。
            targets.Sort((a,b)=>b.hp.CompareTo(a.hp));
            for(int i=0;i<4;i++){
                var m=targets[i%targets.Count];
                Vector2 origin=hero+new Vector2(i%2==0?-55:55,i<2?-36:36);
                Hit(m,power*1.15f,-1);
                fx.Add((6,origin,m.pos,tick+13));
            }
        }else{
            foreach(var m in targets){
                if(skill==0)m.stun=tick+(m.general||m==boss||m==elite?15:75);
                Hit(m,power*(skill==0?.85f:2.25f),-1);
            }
            fx.Add((4+skill,hero,hero,tick+15));
        }
        artReady=tick+(vanquished?150:relic?210:270);
        Active.RemoveAll(m=>m.hp<=0);
    }
}
