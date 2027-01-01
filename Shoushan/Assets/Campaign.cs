using UnityEngine;

public sealed partial class Defense {
    // 普通波和四将各用独立时钟，沿用参考图的最快间隔。
    public readonly bool campaign;
    public int Duration=>campaign?960:300;
    public int WaveCount=>campaign?9:3;
    public int GeneralsDown {get;private set;}
    public int commanders,repairs;
    public int NextWave=>wave<WaveCount?(campaign?(wave+1)*85:Times[wave]):int.MaxValue;
    public int NextRaid=>campaign&&commanders<2?(commanders+1)*400:int.MaxValue;
    public int Finale=>campaign?900:Times[3];
    public int NextEvent=>Mathf.Min(NextWave,Mathf.Min(NextRaid,Finale));
    public string NextName=>NextEvent==Finale?"妖王降临":NextEvent==NextRaid?"四将来袭":"南路来袭";
    public bool Enraged=>campaign&&boss!=null&&boss.hp<=boss.max*.5f;
    public float StrikeRadius {get;private set;}=64;
    public bool Repair(){
        if(!campaign||Paused||cave||hp>=12||field.Count!=0||!Pay(120))return false;
        hp=Mathf.Min(12,hp+3);repairs++;return true;
    }
    void Raid(){
        commanders++;
        for(int i=0;i<4;i++){
            bool archer=i>=2;
            int side=i%2==0?-1:1;
            var origin=Ridge.Spawn+new Vector2(side*(archer?65:34),archer?56:0);
            int hpBase=commanders==1?1450:2600;
            field.Add(new Mob(origin,archer?hpBase*2/3:hpBase,archer?46:54,25){
                column=side*(archer?3:1),general=true,archer=archer
            });
        }
    }
    void Events(){
        if(tick==NextWave*30L)Invade();
        if(tick==NextRaid*30L)Raid();
        if(tick==Finale*30){
            boss=new Mob(Ridge.Spawn,campaign?15500:4600,campaign?41:55,0);
            field.Add(boss);strikeTick=tick+90;
            if(!campaign)wave++;
        }
        if(boss==null)return;
        if(tick==strikeTick-30){
            strike=hero;
            StrikeRadius=Enraged?83:64;
        }
        if(tick==strikeTick){
            if(!cave&&Vector2.Distance(hero,strike)<StrikeRadius)Hurt(StrikeRadius>64?35:22);
            strikeTick+=Enraged?66:105;
        }
    }
    // 近战逼近阵心，弓将留在南侧射击。首次到位后给两秒拦截时间。
    void AdvanceGeneral(Mob m){
        Vector2 anchor=Home+new Vector2(21*m.column,m.archer?156:12);
        if(Vector2.Distance(m.pos,anchor)>1){
            m.pos=Vector2.MoveTowards(m.pos,anchor,m.speed/30);
            return;
        }
        if(m.fire==0)m.fire=tick+60;
        if(tick<m.fire)return;
        m.fire=tick+(m.archer?90:75);
        if(--hp<=0)reason="阵眼已破";
    }
}
