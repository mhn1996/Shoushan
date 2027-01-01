using UnityEngine;

public sealed partial class Game {
    bool journal;
    static readonly string[] ArtDetails={"震慑群妖 2.5 秒","近身范围重击","四道剑影追击"};
    static Rect ArtChoice(int i)=>new Rect(293+i*207,94,195,122);
    static readonly Rect FuseButton=new Rect(301,431,591,45);
    void JournalInput(){
        for(int i=0;i<3;i++)if(Click(ArtChoice(i)))run.art=i;
        if(Input.GetKeyDown(KeyCode.Alpha1))run.art=0;
        if(Input.GetKeyDown(KeyCode.Alpha2))run.art=1;
        if(Input.GetKeyDown(KeyCode.Alpha3))run.art=2;
        if(Input.GetKeyDown(KeyCode.F)||(!run.relic&&Click(FuseButton)))run.Fuse();
    }
    void Journal(){
        var g=run;
        Heading("绝学行囊","传承","J  /  返回战局");
        Text(222,12,501,"1、2、3 切换绝学    ·    空格施放    ·    共享冷却",16,Soot);
        StudyFigure(26,85,337);
        WashBand(28,428,228,46);
        Text(31,433,222,$"{Defense.Realms[g.realm]}  {g.level}   ·   {Defense.Arts[g.art]}",17,Gold);
        InkPanel(270,68,654,425);
        for(int i=0;i<3;i++){
            var r=ArtChoice(i);
            bool chosen=i==g.art;
            Box(r.x,r.y,r.width,r.height,chosen?Seal:r.Contains(Pointer)?Pine:Hex("323A34"));
            GearIcon(i+6,r.x+74,102,47);
            Text(r.x,148,r.width,$"{i+1}  {Defense.Arts[i]} {(chosen?"· 已选":"")}",17,Gold);
            Text(r.x,177,r.width,ArtDetails[i],15,Ivory);
        }
        Text(292,222,610,$"绝学伤害 +{g.ArtBonus}%    ·    冷却 {(g.vanquished?5:g.relic?7:9)} 秒    ·    持有 {g.Balance} 灵石",16,Jade);
        Box(303,264,588,1,Bronze);
        Gem(new Vector2(597,264),6,Gold);
        Text(292,271,610,g.relic?"山河印    /    已装备":"山河印    /    四将掉落的甲片与弦每件提高绝学伤害 6%",17,Gold);
        GearIcon(9,407,318,30);GearIcon(10,635,318,30);
        Text(441,315,132,$"玄铁甲片 × {g.plates}",16,Ivory);
        Text(666,315,132,$"穿云弦 × {g.strings}",16,Ivory);
        string clue=g.vanquished?"幽篁君已伏诛 · 绝学冷却缩至 5 秒":g.relic?"进入松隐洞按 H，限时 30 秒击败幽篁君":g.seals<3?
            "首波来袭后，在山门按 H，15 秒内依次踏入三处金印":g.CanFuse?(g.stones>=280?"材料齐备 · 按 F 合成山河印":"材料齐备 · 灵石不足"):"击败铁甲将和弓将，分别获得甲片和弦";
        Text(292,353,610,$"南路灵印 {g.seals} / 3    ·    已斩妖将 {g.GeneralsDown} / 8",16,Jade);
        Text(292,383,610,clue,16,Jade);
        if(!g.relic)ActionRow(FuseButton,"F 合成 · 甲片×2 + 弦×2 + 三印 + 280 灵石   /   伤害 +50%，冷却 7 秒",Ivory,g.CanFuse&&g.stones>=280);
    }
    void DrawQuest(Defense g){
        if(!g.Seeking||g.cave)return;
        var p=Defense.Seals[g.seals];
        WorldRing(p,36,Gold,false,2.0f);WorldRing(p,28+5*Mathf.Sin(g.tick*.16f),Jade,false,1.7f);
        if(battle.TryGround(p,false,0,out var at))Gem(at,14,Gold);
        Vector2 line=(p-g.hero).normalized;
        for(int i=1;i<=4;i++)if(battle.TryGround(g.hero+line*(40+i*12),false,0,out var dot))Gem(dot,3+i,Gold);
    }
    void ArtEffect(int skill,Vector2 from,Vector2 to,int remaining){
        if(skill==6){
            if(!battle.TryGround(from,run.cave,battle.Landing(from,run.cave),out var o))return;
            Vector2 q=Vector2.Lerp(from,to,Mathf.Clamp01((14-remaining)*.13f));
            Vector2 end=battle.TryGround(q,run.cave,battle.Landing(q,run.cave),out var e)?e:o;
            Line(o,end,3,Jade);Gem(o,10,Gold);return;
        }
        float age=1-remaining/15f;bool bell=skill==4;
        float r=(bell?245:164)*Mathf.Sqrt(age);
        var color=bell?Hex("FFDA91"):Hex("FF8253");color.a=1-age*.8f;
        WorldRing(from,r,color,run.cave,2.0f);
        if(bell)WorldRing(from,r*.79f,color,run.cave,1.7f);
        for(int i=0;i<12;i++){
            float a=i*Mathf.PI/6;
            var ray=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
            if(battle.TryGround(from+ray*(r*.8f),run.cave,battle.Landing(from+ray*(r*.8f),run.cave),out var p)&&
               battle.TryGround(from+ray*r,run.cave,battle.Landing(from+ray*r,run.cave),out var q))Line(p,q,bell?2:5,color);
        }
    }
}
