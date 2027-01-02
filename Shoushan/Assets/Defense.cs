using System.Collections.Generic;
using UnityEngine;

public sealed partial class Defense {
    public class Mob {
        public Vector2 pos;
        public float hp,max,speed;
        internal int hitTick=-100,criticalTick=-100;
        internal bool lastCritical;
        public bool spirit,general,archer;
        public int fire,stun,gem=-1;
        public float armorLoss;
        public int xp,slow,broken,entry,column;
        public Mob(Vector2 p,int health,int velocity,int reward){
            pos=p;hp=max=health;speed=velocity;xp=reward;
        }
    }
    public static readonly Vector2 Home=Ridge.Project(7648,11616), Center=new Vector2(480,268);
    public static readonly int[] Times={75,155,235,260};
    public static readonly string[] Skills={"飞剑","落雷","冰印"};
    public static readonly string[] Traits={"裂波","回元","破甲","回响","会心","聚财"};
    public static string Detail(int id,int tier){
        switch(id){
            case 0:return $"溅射 {35+10*tier}%";
            case 1:return $"回复 {3+tier} 气血";
            case 2:return $"破甲 {15+10*tier}% · 3秒";
            case 3:return $"每三击追加 {50+15*tier}%";
            case 4:return $"{20+5*tier}% 双倍伤害";
            default:return $"每 {6-tier} 杀多得 1 灵石";
        }
    }
    static readonly int[] Period={17,39,30}, Range={185,222,155};
    public readonly int[] ranks={1,0,0};
    public readonly List<int>[] offers={new List<int>(),new List<int>(),new List<int>()};
    public readonly int[,] grades=new int[3,6], offeredGrades=new int[3,6];
    public const int ForgeMax=3;
    public int ForgeCost=>60<<forge;
    public bool treasure;
    public int forge,spent,treasureKills;
    // 2.79 的 1000 金折算为 1 灵石。小数用整数十分位累计。
    int tenths,fortuneKills;
    public string Balance=>tenths==0?stones.ToString():$"{stones}.{tenths}";
    public bool boughtLarge,boughtTreasure;
    public int shortageUntil;
    bool Pay(int amount){
        if(stones<amount){shortageUntil=tick+45;return false;}
        stones-=amount;spent+=amount;shortageUntil=0;return true;
    }
    public bool Forge(){
        if(Paused||forge>=ForgeMax||!Pay(ForgeCost))return false;
        forge++;
        return true;
    }
    readonly int[] cooldown=new int[3], casts=new int[3];
    public readonly List<int>[] mods={new List<int>(),new List<int>(),new List<int>()};
    public readonly List<Mob> field=new List<Mob>(), room=new List<Mob>();
    readonly List<Mob> targets=new List<Mob>();
    public readonly List<(int skill,Vector2 from,Vector2 to,int until)> fx=new List<(int,Vector2,Vector2,int)>();
    public readonly List<string> changes=new List<string>();
    public Vector2 hero=Ridge.Guard, strike;
    public Mob boss;
    public int tick,life=100,hp=12,level=1,xp,stones,kills,returns,leaks,wave,dash,strikeTick;
    int invulnerable,training,nextCheck,batchStart,batchKills;
    public float clearTime;
    public bool cave,large,pick,won;
    public string reason="";
    public bool Done=>won||reason!="";
    public int Need=>7+level*5+level*level*4;
    public int Seconds=>tick/30;
    public List<Mob> Active=>cave?room:field;
    readonly System.Random rng;
    public Defense(int seed,bool campaign=false){this.campaign=campaign;rng=new System.Random(seed);lootRandom=new System.Random(seed^2718);stones=WashCost;}
    public void Travel(){
        if(Paused)return;
        if(elite!=null)EndTrial(false);
        pending=-1;
        cave=!cave;
        fx.Clear();impacts.Clear();
        hero=cave?Center:Ridge.Guard;
        if(!cave) returns++;
    }
    public void Switch(){
        if(!cave||Paused||elite!=null)return;
        if(mine>=0)mine=-1;
        else if(treasure)treasure=false;
        else{
            if(!large&&!boughtLarge){
                if(!Pay(5))return;
                boughtLarge=true;
            }
            large=!large;
        }
        ResetRoom();
    }
    public void ToggleTreasure(){
        if(!cave||Paused||elite!=null)return;
        if(!boughtTreasure){
            if(!Pay(15))return;
            boughtTreasure=true;
        }
        mine=-1;treasure=!treasure;
        ResetRoom();
    }
    void ResetRoom(){
        changes.Add($"{Seconds}s{(mine>=0?GemNames[mine]:treasure?"财":large?"大":"小")}");
        room.Clear();fx.Clear();impacts.Clear();
        batchKills=0;clearTime=0;nextCheck=training;
    }
    public void Dash(Vector2 dir){
        if(Paused||dash>0||dir==Vector2.zero)return;
        Move(dir,105);dash=DashTicks;invulnerable=12;
    }
    void Move(Vector2 dir,float d){
        hero+=dir.normalized*d;
        hero.x=Mathf.Clamp(hero.x,35,925);
        hero.y=Mathf.Clamp(hero.y,cave?103:176,cave?442:1080);
        if(!cave)hero.x=Mathf.Clamp(hero.x,Ridge.Edge(hero.y,false)+12,Ridge.Edge(hero.y,true)-12);
    }
    public const int WashCost=8;
    public int locked=-1;
    public void Lock(int slot){
        if(pick&&slot>=0&&slot<3)locked=locked==slot?-1:slot;
    }
    public bool Wash(){
        if(!pick||Done||!Pay(WashCost))return false;
        for(int s=0;s<3;s++)if(s!=locked)Roll(s,true);
        return true;
    }
    void Roll(int s,bool wash){
        var pool=offers[s];
        int prior=wash?pool[0]:-1;
        pool.Clear();
        int roll=rng.Next(100);
        int count=Mathf.Min(6-mods[s].Count,roll<65?1:roll<90?2:roll<98?3:4);
        while(pool.Count<count){
            int id=rng.Next(Traits.Length);
            if(mods[s].Contains(id)||pool.Contains(id)||(pool.Count==0&&id==prior))continue;
            int grade=rng.Next(100);
            offeredGrades[s,id]=grade<65?0:grade<93?1:2;
            pool.Add(id);
        }
    }
    void Offer(){
        if(xp<Need)return;
        xp-=Need;level++;pick=true;
        for(int s=0;s<3;s++)Roll(s,false);
    }
    public void Choose(int s){
        if(!pick||s<0||s>=3)return;
        ranks[s]++;
        foreach(int id in offers[s]){
            if(mods[s].Count==4)mods[s].RemoveAt(0);
            mods[s].Add(id);grades[s,id]=offeredGrades[s,id];
        }
        locked=-1;pick=false;Offer();
    }
    void Train(){
        if(training++<nextCheck)return;
        nextCheck+=63;
        if(room.Count>5)return;
        if(room.Count==0&&batchKills==0)batchStart=training;
        for(int i=0;i<15;i++){
            float a=2*Mathf.PI*i/15+(float)rng.NextDouble()*.24f-.12f;
            var p=Center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*rng.Next(125,171);
            room.Add(mine>=0?new Mob(p,GemHP[mine],22+mine*4,0){gem=mine,column=i}:treasure?new Mob(p,240,29,0){spirit=true,column=i}:new Mob(p,large?80:10,large?30:24,large?5:1){column=i});
        }
    }
    void Invade(){
        int total=campaign?30:18+wave*6;
        for(int i=0;i<total;i++){
            var start=Ridge.Spawn+new Vector2((i%5-2)*25,i%2*9);
            int health=campaign?24+wave*18+wave*wave:24+wave*28;
            var m=new Mob(start,health,campaign?76+wave*4:81+wave*7,2);
            m.entry=tick+i/5*14;
            m.column=i%5-2;
            field.Add(m);
        }
        wave++;
    }
    void Hurt(int damage){
        if(invulnerable>0)return;
        life=Mathf.Max(0,life-Mathf.Max(1,Mathf.RoundToInt(damage*(1-.01f*Reduction))));invulnerable=30;
        if(life==0)reason="力竭倒下";
    }
    void Advance(List<Mob> group){
        bool inside=group==room;
        Vector2 goal=inside?hero:Home;
        for(int i=group.Count-1;i>=0&&!Done;i--){
            var m=group[i];
            if(tick<m.entry)continue;
            if(m.stun>tick)continue;
            if(m.general){AdvanceGeneral(m);continue;}
            float d=Vector2.Distance(m.pos,goal);
            if(inside&&d<25)Hurt(m.gem>=0?2+m.gem:!treasure&&large?3:2);
            else if(!inside&&d<29){
                if(m==boss){if(tick%30==0)hp--;}
                else{leaks++;hp--;group.RemoveAt(i);}
                if(hp<=0)reason="阵眼已破";
            }else{
                float speed=m.speed*(m!=boss&&m.slow>tick?.55f:1);
                // 单路五列，最后一段再向阵心收拢。
                  var target=goal;
                  if(!inside && m!=boss && m.pos.y>Home.y+106)target.x+=m.column*26;
                  m.pos=Vector2.MoveTowards(m.pos,target,speed/30);
            }
        }
    }
    // 衍生伤害也只走结算，不再触发施法。
    void Hit(Mob m,float power,int s){
        m.lastCritical=false;
        if(m.hp<=0)return;
        m.hitTick=tick;
        if(CritChance>0&&lootRandom.Next(100)<CritChance){power*=2;m.criticalTick=tick;m.lastCritical=true;}
        m.hp-=power*(1+.08f*forge+.01f*DamageBonus)*(m.broken>tick?.8f+.2f*m.armorLoss:.8f);
        if(m.hp>0)return;
        kills++;
        Loot(m);
        if(m==elite)return;
        xp+=m.xp;
        if(Cost>0)essence+=m.xp;
        if(m.general){
            GeneralsDown++;stones+=50;
            if(m.archer)strings++;else plates++;
        }
        else if(!cave)stones++;
        else if(m.spirit){treasureKills++;stones+=10;}
        else if(m.gem<0){
            tenths+=m.xp==5?5:2;
            stones+=tenths/10;tenths%=10;
        }
        if(s>=0&&mods[s].Contains(5)&&++fortuneKills>=6-grades[s,5]){fortuneKills=0;stones++;}
        if(cave&&++batchKills==15){
            clearTime=(training-batchStart)/30f;batchKills=0;batchStart=training;
        }
    }
    void Cast(int s){
        int rank=ranks[s];
        var traits=mods[s];
        int power=s==0?14+12*(rank-1):s==1?34*rank:17*rank;
        int count=s==0?1+rank/2+(suits[0]==6?3:0):s==1?3:targets.Count;
        cooldown[s]=Mathf.RoundToInt(Period[s]*(1-.08f*gear[0]));casts[s]++;
        bool focus=traits.Contains(4)&&rng.NextDouble()<.2+.05*grades[s,4];
        if(focus)power*=2;
        if(traits.Contains(1))life=Mathf.Min(MaxLife,life+3+grades[s,1]);
        bool echo=traits.Contains(3)&&casts[s]%3==0;
        for(int i=0;i<Mathf.Min(count,targets.Count);i++){
            var m=targets[i];
            if(traits.Contains(2)){m.broken=tick+90;m.armorLoss=.15f+.1f*grades[s,2];}
            if(s==2)m.slow=tick+42;
            if(focus)m.criticalTick=tick;
            Hit(m,power,s);
            bool critical=focus||m.lastCritical;
            if(echo)Hit(m,power*(.5f+.15f*grades[s,3]),s);
            RecordImpact(m,s,critical||m.lastCritical);
            fx.Add((s,hero,m.pos,tick+6));
        }
        if(traits.Contains(0)){
            var first=targets[0];
            foreach(var m in Active)
                if(tick>=m.entry&&m!=first&&Vector2.Distance(m.pos,first.pos)<=82)Hit(m,power*(.35f+.1f*grades[s,0]),s);
            fx.Add((3,hero,first.pos,tick+6));
        }
        Active.RemoveAll(m=>m.hp<=0);
    }
    void Attack(){
        for(int s=0;s<3;s++){
            if(--cooldown[s]>0||ranks[s]==0)continue;
            targets.Clear();
            foreach(var m in Active)
                if(tick>=m.entry&&Vector2.Distance(hero,m.pos)<=Range[s])targets.Add(m);
            if(targets.Count==0)continue;
            targets.Sort((a,b)=>(a.pos-hero).sqrMagnitude.CompareTo((b.pos-hero).sqrMagnitude));
            Cast(s);
        }
    }
    public void Step(Vector2 dir){
        if(Paused)return;
        if(++tick>=Duration*30){reason="未能及时斩妖";return;}
        if(tick%30==0){
            if(suits[1]==6)life=Mathf.Min(MaxLife,life+4);
            if(!cave&&Vector2.Distance(hero,Home)<130)life=Mathf.Min(MaxLife,life+2);
        }
        dash--;invulnerable--;Move(dir,(235f+gear[2]*16+strength[3]*5)/30);
        while(impacts.Count>0&&tick-impacts[0].start>=13)impacts.RemoveAt(0);
        while(fx.Count>0&&fx[0].until<=tick)fx.RemoveAt(0);
        TrackSeals();
        Events();
        Advance(field);
        if(cave&&!Done){
            if(elite!=null)Duel();
            else{Train();Advance(room);}
        }
        if(Done)return;
        UseArt();
        Attack();
        if(elite!=null&&elite.hp<=0){EndTrial(true);return;}
        if(boss!=null&&boss.hp<=0)won=true;
        else Offer();
    }
}
