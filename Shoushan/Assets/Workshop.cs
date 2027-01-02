using UnityEngine;

public sealed partial class Game {
    bool inventory;
    int slot,family,grade;
    string receipt="";
    static readonly string[] QualityColors={"E2EBF4","78E597","70C7FF","D498FF","FFB152","FF6B63"};
    static readonly string[] SlotTitles={"法剑","法袍","玉佩","灵靴","戒指","法宝"};
    void Emblem(int id,float x,float y,float side,Color color){
        Box(x-1,y-1,side+2,side+2,color);
        GearIcon(id,x,y,side);
    }
    static Rect SlotRow(int i)=>new Rect(36,106+i*51,258,46);
    static Rect FamilyRow(int i)=>new Rect(330,107+i*66,294,60);
    static Rect WorkshopAction(int i)=>i<3?new Rect(330,242+i*38,294,35):
        i==3?new Rect(674,257,236,38):new Rect(674,304+(i-4)*35,236,33);
    static Rect GradeArrow(int i)=>new Rect(662+223*i,173,37,38);
    static readonly KeyCode[] WorkshopKeys={KeyCode.Space,KeyCode.B,KeyCode.F,KeyCode.Return,KeyCode.Z,KeyCode.X};
    void WorkshopClick(Vector2 mouse){
        for(int i=0;i<6;i++)if(SlotRow(i).Contains(mouse)){slot=i;receipt="";return;}
        for(int i=0;i<2;i++){
            if(FamilyRow(i).Contains(mouse)){family=i;receipt="";return;}
            if(GradeArrow(i).Contains(mouse)){grade=(grade+(i==0?5:1))%6;receipt="";return;}
        }
        for(int i=0;i<WorkshopKeys.Length;i++)if(WorkshopAction(i).Contains(mouse)){ApplyWorkshop(i);return;}
    }
    void InventoryInput(){
        if(Input.GetMouseButtonDown(0)){WorkshopClick(Pointer);return;}
        for(int i=0;i<6;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))){slot=i;receipt="";}
        if(Input.GetKeyDown(KeyCode.Q)||Input.GetKeyDown(KeyCode.E)){family=1-family;receipt="";}
        if(Input.GetKeyDown(KeyCode.LeftArrow)){grade=(grade+5)%6;receipt="";}
        if(Input.GetKeyDown(KeyCode.RightArrow)){grade=(grade+1)%6;receipt="";}
        for(int i=0;i<WorkshopKeys.Length;i++){
            if(Input.GetKeyDown(WorkshopKeys[i])||(i==3&&Input.GetKeyDown(KeyCode.KeypadEnter))){
                ApplyWorkshop(i);return;
            }
        }
    }
    void ApplyWorkshop(int action){
        var g=run;
        if(action==0)receipt=g.Wear(family,slot)?"已装备 · "+Defense.ItemNames[family,slot]:"尚未获得这件装备";
        else if(action==1){
            SyncMotion();
            if(g.Temper(slot)){receipt="部位强化成功";tempered=slot;temperTime=Time.unscaledTime;}
            else{tempered=-1;receipt=g.worn[slot]<0?"请先装备":g.temper[slot]>=5?"已强化至上限":"灵石不足";}
        }
        else if(action==2)receipt=g.Merge(family,slot)?"合成成功 · 品质提升":"需要两件同品质装备和足够灵晶";
        else if(action==3)
            receipt=g.Buy(family,slot,grade)?"已购入 "+Defense.Qualities[grade]+"·"+Defense.ItemNames[family,slot]:"灵晶不足";
        else if(action==4)receipt=g.Exchange(true)?"已兑换 10 灵晶":"灵石不足";
        else if(action==5)receipt=g.Exchange(false)?"已兑换 100 灵石":"灵晶不足";
    }
    void Workshop(){
        var g=run;
        Heading("炼器阁","铸器","I  /  返回战局");
        Text(223,13,494,$"灵石 {g.Balance}    灵晶 {g.crystals}    拾取 {g.found}    合成 {g.crafted}",16,Soot);
        InkPanel(26,59,278,362);
        Text(26,65,278,"1 – 6   选择部位",16,Gold);
        for(int i=0;i<6;i++){
            int y=106+i*51;
            int q=g.Equipped(i);
            var c=q<0?Hex("869BA9"):Hex(QualityColors[q]);
            Box(36,y,258,46,slot==i?Pine:Hex(SlotRow(i).Contains(Pointer)?"454D41":"303731"));
            if(i==slot)Box(36,y,3,46,Gold);
            Emblem(i,47,y+6,34,c);
            string name=q<0?SlotTitles[i]+"   /   未装备":Defense.ItemNames[g.worn[i],i]+"  +"+g.temper[i];
            Text(82,y-5,202,$"{i+1}    {name}",16,slot==i?Ivory:c);
            if(q>=0)Text(82,y+13,202,Defense.Stat(i,q+1+g.temper[i]),12,Jade);
        }
        if(tempered>=0&&pageOwner==g&&Progress(temperTime,.4f)<1)Sweep(SlotRow(tempered),Progress(temperTime,.4f));
        InkPanel(319,59,316,362);
        Text(319,65,316,"Q / E   切换套装    ·    背包含穿戴件",14,Gold);
        for(int f=0;f<2;f++){
            int y=107+f*66;
            Box(330,y,294,60,f==family?Pine:Hex(FamilyRow(f).Contains(Pointer)?"454D41":"303731"));
            Text(332,y-1,290,$"{Defense.ItemNames[f,slot]}    {(g.worn[slot]==f?"已装备":f==family?"已选中":"")}",16,f==family?Gold:Color.white);
            for(int q=0;q<6;q++)Text(333+q*48,y+25,48,$"{Defense.Qualities[q]} {g.stock[f,slot,q]}",13,Hex(QualityColors[q]));
        }
        int best=g.Best(family,slot),pair=g.Pair(family,slot);
        ActionRow(WorkshopAction(0),best<0?"尚未获得，可在右侧购买":"空格  穿戴最高品质    "+Defense.Stat(slot,best+1+g.temper[slot]),Jade);

        ActionRow(WorkshopAction(1),g.temper[slot]>=5?"部位已满阶":$"B 强化当前部位   {g.TemperCost(slot)} 灵石",Gold);
        ActionRow(WorkshopAction(2),pair<0?"F 合成    ·    同款同品质两件升一品":$"F 合成  {Defense.Qualities[pair]} × 2 → {Defense.Qualities[pair+1]}    {Defense.MergeCost(pair)} 灵晶",Gold);
        Text(320,361,314,"优先合成高品    ·    换装保留强化",13,Color.white);
        InkPanel(650,59,284,362);
        Text(650,65,284,"灵晶商店",17,Gold);
        var shade=Hex(QualityColors[grade]);
        Emblem(slot,760,107,64,shade);
        Text(700,174,184,$"{Defense.Qualities[grade]} · {Defense.ItemNames[family,slot]}",18,shade);
        for(int i=0;i<2;i++)ActionRow(GradeArrow(i),i==0?"〈":"〉",Gold);
        Text(650,212,284,Defense.Stat(slot,grade+1+g.temper[slot]),15,Jade);
        
        ActionRow(WorkshopAction(3),$"回车  购买    {Defense.Price(grade)} 灵晶",Ivory,true);
        ActionRow(WorkshopAction(4),"Z   100 灵石 → 10 灵晶",Ivory);
        ActionRow(WorkshopAction(5),"X   10 灵晶 → 100 灵石",Ivory);
        Text(650,378,284,"洞府 7 / 8 / 9   刷取灵晶",14,Jade);
        WashBand(4,426,950,44);
        Text(25,431,450,$"雷系 {g.Pieces(0)}/6   ·   2 伤害 +8%    4 会心 +10%    6 飞剑 +3",14,Gold);
        Text(480,431,455,$"山系 {g.Pieces(1)}/6   ·   2 减伤 +8%    4 气血 +50    6 每秒回血 4",14,Jade);
        WashBand(108,471,744,43,receipt!="");
        Text(150,473,660,receipt!=""?receipt:"试炼与四将必掉装备   ·   洞府每百杀一件   ·   普通妖潮有概率掉落",16,Gold);
    }
}
