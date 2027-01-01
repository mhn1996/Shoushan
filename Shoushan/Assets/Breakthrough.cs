using UnityEngine;

public sealed partial class Defense {
    // 与参悟经验同源，单独记账，避免自动升级抢先花掉突破修为。
    static readonly int[] Costs={10,50,200,500,1500,2000};
    static readonly int[] EliteHealth={240,800,1800,3100,5100,7400};
    public static readonly string[] Realms={"炼气","筑基","金丹","元婴","化神","炼虚","合道"};
    public static readonly string[] GearNames={"流光剑","玄鳞甲","踏云靴"};
    public readonly int[] gear=new int[3];
    public int realm,essence,deadline,slamTick,impactUntil,retryUntil;
    public Mob elite;
    public Vector2 slam;
    public bool reward;
    public bool Paused=>pick||reward||Done;
    public int MaxLife=>100+realm*10+gear[1]*25+ExtraLife;
    public int DashTicks=>60-gear[2]*10;
    public int Cost=>realm<(campaign?Costs.Length:3)?Costs[realm]:0;
    public bool Ready=>Cost>0&&essence>=Cost;
    public int Radius=>hidden?(hollow?156:84):52+realm*10;
    public bool Warning=>elite!=null&&tick>=slamTick-30;
    public bool Challenge(){
        if(Paused||!cave||elite!=null||!Ready)return false;
        ResetRoom();
        retryUntil=impactUntil=0;
        hero=Center;
        elite=new Mob(Center+Vector2.down*134,EliteHealth[realm],36+realm*9,0);
        room.Add(elite);
        deadline=tick+600;
        slamTick=tick+60;
        return true;
    }
    void EndTrial(bool cleared){
        elite=null;
        ResetRoom();
        if(hidden){
            hidden=false;
            if(cleared){
                vanquished=true;stones+=400;artReady=tick;
                Announce("幽篁君已伏诛 · 灵石 +400，绝学冷却缩至 5 秒");
            }
            return;
        }
        if(!cleared)return;
        // 精英掉落本阶证明并即时消耗，每阶一次。
        essence-=Cost;
        realm++;
        life+=10;
        reward=true;
    }
    public void Equip(int slot){
        if(!reward||slot<0||slot>=gear.Length||gear[slot]>=3)return;
        gear[slot]++;
        if(slot==1)life+=25;
        if(slot==2)dash=Mathf.Min(dash,DashTicks);
        reward=false;
    }
    void Duel(){
        if(tick>=deadline){
            retryUntil=tick+75;
            EndTrial(false);
            return;
        }
        if(tick==slamTick-30){
            hollow=hidden&&!hollow;
            slam=hollow?elite.pos:hero;
        }
        if(!Warning&&tick>=impactUntil&&elite.stun<=tick)elite.pos=Vector2.MoveTowards(elite.pos,hero,elite.speed/30);
        if(tick==slamTick){
            impactUntil=tick+9;
            float distance=Vector2.Distance(hero,slam);
            if(distance<Radius&&(!Hollow||distance>60))Hurt(hidden?48:18+realm*6);
            slamTick+=hidden?66:Mathf.Max(54,87-12*realm);
        }
    }
}
