using UnityEngine;

// 编辑器回归与 -verify 共用同一输入序列，不改属性或计时。
public static class CampaignCheck {
    // 正常开局：先发育，第二次回防后兑换第一档，靠击杀购买后两档。
    public static void WorkshopStep(Defense g){
        bool farm=g.Seconds>=195&&g.Seconds<246||g.Seconds>=275&&g.Seconds<330;
        if(g.Paused||!farm||!g.cave||g.elite!=null||g.crafted>0){
            if(!farm&&g.mine>=0&&!g.Paused)g.Switch();
            InputStep(g,0);
            return;
        }
        if(!g.unlocked[0]){
            if(g.stones<100){InputStep(g,0);return;}
            g.Exchange(true);g.Mine(0);
        }else if(!g.unlocked[1]&&g.crystals>=100)g.Mine(1);
        else if(!g.unlocked[2]&&g.crystals>=Defense.GemPrice[2])g.Mine(2);
        else if(g.unlocked[2]&&g.mine!=0&&g.crystals<150&&g.Seconds>=226)g.Mine(0);
        else if(g.unlocked[2]&&g.crystals>=150){
            for(int s=0;s<6;s++){
                g.Buy(0,s,0);g.Wear(0,s);
            }
            g.Buy(0,0,0);g.Merge(0,0);g.Temper(0);g.Switch();
        }
        g.Step(Vector2.zero);
    }
    public static void InputStep(Defense g,int build,bool quest=false){
        if(g.pick){
            g.Choose(g.ranks[build]<6?build:g.ranks[1]<10?1:0);
            return;
        }
        if(g.reward){g.Equip(g.gear[0]<3?0:g.gear[1]<2?1:2);return;}
        if(g.Done)return;
        int lead=g.NextEvent-g.Seconds;
        if(quest){
            if(g.wave>0&&g.seals<3&&g.field.Count==0&&!g.cave&&lead>20){
                if(!g.Seeking)g.Venture();
                g.Step(Defense.Seals[g.seals]-g.hero);
                return;
            }
            if(g.CanFuse&&g.stones>=280)g.Fuse();
            if(g.relic&&!g.vanquished&&g.cave&&g.elite==null&&lead>36)g.Venture();
            if(g.hidden){
                g.art=2;g.RequestArt();
                if(g.Warning&&!g.Hollow&&g.slamTick-g.tick==7)g.Dash(g.hero.x<480?Vector2.right:Vector2.left);
                g.Step(g.Warning?Vector2.zero:g.elite.pos-g.hero);
                return;
            }
        }
        bool defend=lead<=6||g.field.Count!=0;
        if(!g.cave&&g.field.Count==0&&g.hp<12)g.Repair();
        if(g.cave==defend)g.Travel();
        if(g.cave){
            if(!g.large&&g.level>=4)g.Switch();
            if(g.Ready&&g.level>=3+g.realm*2&&lead>28)g.Challenge();
            if(g.Warning&&g.slamTick-g.tick==7)g.Dash(g.hero.x<480?Vector2.right:Vector2.left);
        }
        if(g.stones>=g.ForgeCost)g.Forge();
        var dir=Vector2.zero;
        if(!g.cave){
            float y=660;
            foreach(var m in g.field)y=Mathf.Min(y,m.pos.y-68);
            dir=new Vector2(480,Mathf.Max(330,y))-g.hero;
            if(dir.sqrMagnitude<80)dir=Vector2.zero;
            if(g.boss!=null&&g.tick>=g.strikeTick-16)dir=g.strike.x<480?Vector2.right:Vector2.left;
        }
        g.Step(dir);
    }
}
