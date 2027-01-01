using UnityEngine;
using System;

public static class Checks {
    public static void Run(Action<string> log){
        var check=new Defense(8);
        check.Travel();check.Step(Vector2.zero);
        if(check.room.Count!=14) throw new Exception("Opening sword");
        check.Switch();check.Step(Vector2.zero);
        if(check.room.Count!=15||check.room[0].max!=80||check.room[0].xp!=5)throw new Exception("Tier");
        check.tick=8999;check.Step(Vector2.zero);
        if(check.won||!check.Done)throw new Exception("Timeout");
        for(int i=0;i<8;i++){
            float a=i*Mathf.PI/4;
            if(Actors.Direction(new Vector2(Mathf.Cos(a),Mathf.Sin(a)))!=i)throw new Exception("Facing");
        }
        string Repeat(){
            var g=new Defense(10){stones=Defense.WashCost};
            g.mods[1].AddRange(new[]{1,2,3,4});
            g.xp=g.Need;g.Step(Vector2.zero);
            string State(int s)=>string.Join(",",g.offers[s].ConvertAll(i=>i+"."+g.offeredGrades[s,i]));
            string keep=State(0);int first=g.offers[1][0];
            g.Lock(0);
            if(!g.Wash()||g.stones!=0||State(0)!=keep||g.offers[1][0]==first)throw new Exception("Wash");
            string result=State(1)+State(2);
            if(g.Wash()||result!=State(1)+State(2)||g.stones!=0)throw new Exception("Balance");
            g.Choose(0);
            if(g.locked!=-1||g.pick||g.tick!=1)throw new Exception("Lock reset");
            return result;
        }
        if(Repeat()!=Repeat())throw new Exception("Wash seed");
        log("Facing and wash PASS");
        var coin=new Defense(71){stones=15};coin.ranks[0]=5;
        coin.Travel();coin.ToggleTreasure();
        for(int i=0;i<1300 && coin.stones<60;i++)coin.Step(Vector2.zero);
        if(coin.xp!=0||coin.stones!=60||coin.treasureKills!=6||!coin.Forge()||coin.Forge()||coin.stones!=0)throw new Exception("Treasure");
        coin.ToggleTreasure();
        if(coin.room.Count!=0||coin.treasure)throw new Exception("Return");
        coin.ToggleTreasure();
        if(!coin.treasure||coin.spent!=75)throw new Exception("Unlock charged twice");
        coin.stones=420;
        if(!coin.Forge()||!coin.Forge()||coin.Forge()||coin.stones!=60)throw new Exception("Forge cap");
        int lengths=0;
        for(int seed=0;seed<200;seed++){
            var test=new Defense(seed);
            for(int r=0;r<8;r++){
                test.xp=test.Need;test.Step(Vector2.zero);
                lengths|=1<<test.offers[0].Count;test.Choose(0);
                if(test.mods[0].Count>4||new System.Collections.Generic.HashSet<int>(test.mods[0]).Count!=test.mods[0].Count)throw new Exception("Mods");
            }
        }
        if(lengths!=30)throw new Exception("Trait distribution");
        log("M3 economy and traits PASS");
        int passed=0;
        for(int build=0;build<4;build++){
            for(int seed=1;seed<=3;seed++){
                var g=new Defense(seed);
                g.Travel();
                while(!g.Done){
                    if(g.pick){
                        int tick=g.tick;
                        g.Step(Vector2.right);
                        if(g.tick!=tick)throw new Exception("Pause");
                        g.Choose(build==3?0:g.ranks[build]<5?build:(build+1)%3);
                        continue;
                    }
                    int t=g.Seconds;
                    if(build!=3&&g.cave&&(t==70||t==150||t==230))g.Travel();
                    if(!g.cave&&g.field.Count==0&&(t==95||t==175))g.Travel();
                    if(!g.large&&g.cave&&g.level>=4&&g.clearTime>0&&g.clearTime<=10.5f)g.Switch();
                    var dir=Vector2.zero;
                    if(g.cave){
                        float a=g.tick*.068f;
                        dir=Defense.Center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*62-g.hero;
                    }
                    if(g.boss!=null){
                        if(g.tick>=g.strikeTick-18)dir=g.strike.x<480?Vector2.right:Vector2.left;
                        else dir=new Vector2(480,Mathf.Max(Ridge.Guard.y,g.boss.pos.y-95))-g.hero;
                    }
                    g.Step(dir);
                }
                log($"build={build} seed={seed} t={g.Seconds} won={g.won} hp={g.hp} life={g.life} leaks={g.leaks} returns={g.returns} stones={g.stones} tier={string.Join(",",g.changes)}");
                if(build==3?g.hp==0:g.won&&g.hp>0&&g.returns==3)passed++;
            }
        }
        if(passed!=12)throw new Exception($"Passed {passed}/12");
        log("Unity M1 PASS");
        for(int seed=1;seed<=3;seed++){
            var g=new Defense(seed);
            g.Travel();
            while(!g.Done){
                if(g.pick){
                    if(g.stones>=Defense.WashCost&&g.level%2==0){g.Lock(1);g.Wash();}
                    g.Choose(g.ranks[0]<5?0:1);
                    continue;
                }
                int t=g.Seconds;
                if(g.cave&&(t==70||t==150||t==230))g.Travel();
                if(!g.cave&&g.field.Count==0&&(t==95||t==175))g.Travel();
                if(g.cave){
                    bool farm=t>=50&&t<64||t>=120&&t<130;
                    if(g.treasure!=farm)g.ToggleTreasure();
                    if(!farm&&!g.large&&g.level>=4)g.Switch();
                }
                if(g.stones>=g.ForgeCost+(g.boughtTreasure?0:15))g.Forge();
                var dir=g.boss==null?Vector2.zero:new Vector2(480,Mathf.Max(Ridge.Guard.y,g.boss.pos.y-95))-g.hero;
                if(g.boss!=null&&g.tick>=g.strikeTick-18)dir=g.strike.x<480?Vector2.right:Vector2.left;
                g.Step(dir);
            }
            log($"mixed seed={seed} won={g.won} t={g.Seconds} hp={g.hp} forge={g.forge} spent={g.spent} treasure={g.treasureKills} stones={g.stones} reason={g.reason}");
            if(!g.won||g.returns!=3||g.treasureKills<12||g.forge!=3)throw new Exception("Mixed route");
        }
        log("M3 mixed PASS");
        CheckTrials(log);
    }
    static void CheckTrials(Action<string> log){
        var g=new Defense(8);
        g.Travel();
        if(g.Challenge())throw new Exception("Trial entry");
        g.essence=10;
        g.Challenge();g.Switch();g.ToggleTreasure();
        if(g.room.Count!=1||g.elite==null||g.treasure||g.large)throw new Exception("Trial lock");
        g.Travel();
        if(g.cave||g.elite!=null||g.essence!=10||g.realm!=0)throw new Exception("Retreat");
        g.Travel();g.Challenge();
        g.elite.hp=100000;
        for(int i=0;i<600;i++){
            if(g.Warning&&g.slamTick-g.tick==7)g.Dash(g.hero.x<480?Vector2.right:Vector2.left);
            g.Step(Vector2.zero);
        }
        if(g.Done||g.elite!=null||g.realm!=0||g.essence!=10||g.reward)throw new Exception("Trial timeout");
        for(int seed=1;seed<=3;seed++){
            g=new Defense(seed);g.Travel();
            while(!g.Done){
                if(g.reward){
                    int before=g.tick;
                    g.Step(Vector2.right);g.Travel();
                    if(g.tick!=before||!g.cave)throw new Exception("Reward pause");
                    g.Equip(seed-1);g.Equip(seed-1);
                    continue;
                }
                if(g.pick){g.Choose(g.ranks[0]<5?0:1);continue;}
                int t=g.Seconds;
                if(g.cave&&(t==70||t==150||t==230))g.Travel();
                if(!g.cave&&g.field.Count==0&&(t==95||t==175))g.Travel();
                if(g.cave&&!g.large&&g.level>=4)g.Switch();
                int next=g.wave<4?Defense.Times[g.wave]:300;
                if(g.cave&&g.Ready&&g.level>=3+g.realm*3&&next-t>25)g.Challenge();
                if(g.Warning&&g.slamTick-g.tick==7)g.Dash(g.hero.x<480?Vector2.right:Vector2.left);
                var dir=g.boss==null?Vector2.zero:new Vector2(480,Mathf.Max(Ridge.Guard.y,g.boss.pos.y-95))-g.hero;
                if(g.boss!=null&&g.tick>=g.strikeTick-18)dir=g.strike.x<480?Vector2.right:Vector2.left;
                g.Step(dir);
            }
            log($"trial seed={seed} realm={g.realm} gear={string.Join(",",g.gear)} t={g.Seconds} life={g.life} won={g.won} reason={g.reason}");
            if(!g.won||g.realm!=3||g.gear[seed-1]!=3||g.returns!=3||g.life>g.MaxLife)throw new Exception("Trial route");
        }
        var siege=new Defense(2){tick=74*30,essence=10};
        siege.Travel();siege.Challenge();
        for(int i=0;i<360&&!siege.Done;i++)siege.Step(Vector2.zero);
        if(siege.hp!=0||siege.realm!=0||siege.reward)throw new Exception("Trial must not pause invasion");
        log("M3 trials PASS");
        int cleared=0;
        for(int i=0;i<3;i++){
            var longGame=new Defense(i+1,true);
            for(int n=0;n<30000&&!longGame.Done;n++)CampaignCheck.InputStep(longGame,i);
            var c=longGame;
            log($"M4 build={i} t={c.Seconds} realm={c.realm} level={c.level} hp={c.hp} leaks={c.leaks} kills={c.kills} guards={c.GeneralsDown} wave={c.wave} won={c.won} reason={c.reason}");
            if(c.won&&c.GeneralsDown==8&&c.wave==9&&c.Seconds>=900&&c.Seconds<960)cleared++;
        }
        if(cleared!=3)throw new Exception("Campaign routes");
        var abandoned=new Defense(18,true);
        abandoned.Travel();
        while(!abandoned.Done&&abandoned.tick<3000){
            if(abandoned.pick)abandoned.Choose(0);
            abandoned.Step(Vector2.zero);
        }
        if(abandoned.hp!=0||abandoned.won)throw new Exception("Campaign neglect");
        var repair=new Defense(12,true){hp=7,stones=120};
        if(!repair.Repair()||repair.hp!=10||repair.stones!=0||repair.Repair())throw new Exception("Repair");
        var raid=new Defense(4,true){tick=399*30,stones=300,hp=10};
        raid.Travel();
        for(int i=0;i<30;i++)raid.Step(Vector2.zero);
        if(raid.field.Count!=4||raid.field.FindAll(m=>m.archer).Count!=2)throw new Exception("Raid spawn");
        raid.Travel();
        if(raid.Repair()||raid.stones!=300)throw new Exception("Repair under siege");
        raid.Travel();
        for(int i=0;i<680&&!raid.Done;i++){
            if(raid.pick)raid.Choose(1);
            raid.Step(Vector2.zero);
        }
        if(raid.hp>=10||!raid.field.Exists(m=>m.archer&&m.fire>0))throw new Exception("Ranged siege");
        var late=new Defense(5,true){tick=959*30};
        for(int i=0;i<30;i++)late.Step(Vector2.zero);
        if(!late.Done||late.won)throw new Exception("Campaign timeout");
        log("M4 PASS");
        CheckSecrets(log);
    }
    static void CheckSecrets(Action<string> log){
        var probe=new Defense(37,true){wave=1,stones=900};
        if(probe.Fuse()||probe.stones!=900||!probe.Venture())throw new Exception("Quest gate");
        for(int i=0;i<450;i++)probe.Step(Vector2.zero);
        if(probe.Seeking||probe.seals!=0||probe.sealEnd!=0)throw new Exception("Seal timeout");
        probe.plates=probe.strings=2;probe.seals=3;probe.stones=279;
        if(probe.Fuse()||probe.plates!=2||probe.strings!=2)throw new Exception("Material loss");
        probe.stones=600;
        if(!probe.Fuse()||probe.Fuse()||probe.stones!=320||probe.plates+probe.strings!=0)throw new Exception("Fuse");
        probe.Travel();probe.Venture();probe.Travel();
        if(probe.hidden||probe.elite!=null||probe.vanquished||!probe.relic)throw new Exception("Hidden retreat");
        for(int i=0;i<3;i++){
            var g=new Defense(1,true){art=i};
            g.RequestArt();g.Step(Vector2.zero);
            if(g.artReady!=0)throw new Exception("Empty cast");
            g.Travel();g.RequestArt();g.Step(Vector2.zero);
            if(g.artReady!=g.tick+270||g.kills==0||!g.fx.Exists(e=>e.skill==4+i))throw new Exception("Art "+i);
            int until=g.artReady;
            g.art=(i+1)%3;g.RequestArt();g.Step(Vector2.zero);
            if(until!=g.artReady)throw new Exception("Shared cooldown");
        }
        var run=new Defense(1,true);
        for(int n=0;n<30000&&!run.Done;n++)CampaignCheck.InputStep(run,0,true);
        log($"M4 quest seals={run.seals} relic={run.relic} secret={run.vanquished} won={run.won} t={run.Seconds} realm={run.realm} reason={run.reason}");
        if(!run.won||!run.vanquished||run.seals!=3||!run.relic||run.plates!=2||run.strings!=2)throw new Exception("Secret route");
        log("M4 secrets PASS");
        EquipmentChecks(log);
    }
    static void EquipmentChecks(Action<string> log){
        var g=new Defense(135,true){stones=100,crystals=0};
        if(g.Buy(0,0,0)||g.Temper(0)||!g.Exchange(true)||!g.Exchange(false)||g.stones!=100)throw new Exception("Currency");
        g.Travel();
        if(g.Mine(0)||!g.Exchange(true)||!g.Mine(0)||g.Mine(1)||g.crystals!=0)throw new Exception("Crystal unlock");
        g.Switch();
        if(!g.Mine(0)||g.crystals!=0)throw new Exception("Crystal repay");
        g.crystals=15000;g.stones=5000;
        for(int i=0;i<6;i++){
            g.Buy(1,i,5);g.Wear(1,i);
        }
        if(g.Reduction!=20||g.MaxLife!=198||g.Pieces(1)!=6)throw new Exception("Mountain set");
        g.life=90;g.tick=29;g.Step(Vector2.zero);
        if(g.life!=94)throw new Exception("Regen");
        for(int i=0;i<5;i++)if(!g.Temper(0))throw new Exception("Temper");
        if(g.Temper(0)||g.Merge(1,0))throw new Exception("Caps");
        g.Buy(0,0,4);g.Buy(0,0,4);g.Wear(0,0);
        g.crystals=79;
        if(g.Merge(0,0)||g.stock[0,0,4]!=2)throw new Exception("Merge cost");
        g.crystals=80;
        if(!g.Merge(0,0)||g.Equipped(0)!=5||g.DamageBonus!=22||g.crystals!=0)throw new Exception("Merge");
        var c=new Defense(1,true);
        for(int n=0;n<30000&&!c.Done;n++)CampaignCheck.WorkshopStep(c);
        log($"M6 route t={c.Seconds} win={c.won} gear={c.Pieces(0)} temper={c.temper[0]} merged={c.crafted} drops={c.found} crystalKills={c.crystalKills} tier={c.unlocked[2]}");
        if(!c.won||c.Pieces(0)!=6||c.crafted<1||c.found<1||!c.unlocked[2])throw new Exception("Workshop route");
        if(c.temper[0]!=1||c.CritChance<10||c.DamageBonus<12)throw new Exception("Thunder bonus");
        for(int tier=0;tier<3;tier++){
            var test=new Defense(101,true){crystals=Defense.GemPrice[tier]};
            test.Travel();
            if(!test.Mine(tier)||test.crystals!=0)throw new Exception("Gem entry");
            test.Step(Vector2.zero);
            if(test.room.Count!=15||test.room[0].max!=Defense.GemHP[tier])throw new Exception("Gem batch");
            test.room[0].hp=1;test.room[0].pos=test.hero;test.art=1;test.RequestArt();
            test.Step(Vector2.zero);
            if(test.crystalKills<1||test.crystals!=test.crystalKills*Defense.GemYield[tier]||test.xp!=0||test.stones!=8)throw new Exception("Gem yield");
            test.Switch();
            if(test.room.Count!=0||test.mine!=-1)throw new Exception("Gem exit");
        }
        log("M5 M6 PASS");
    }
}
