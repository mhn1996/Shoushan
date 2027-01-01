using UnityEngine;

public sealed partial class Defense {
    public static readonly string[,] ItemNames={
        {"雷霄剑","雷云袍","雷纹佩","雷行靴","雷罡戒","雷狱印"},
        {"山岳剑","山岚袍","山玉佩","山泉靴","山石戒","山屏印"}
    };
    public static readonly string[] Qualities={"白","绿","蓝","紫","橙","红"};
    public static readonly string[] GemNames={"晶尘妖","晶髓妖","晶魄妖"};
    public static readonly int[] GemPrice={10,100,500},GemYield={5,15,50},GemHP={80,1200,8000};
    public readonly bool[] unlocked=new bool[3];
    public int mine=-1,crystals,crystalKills,found,crafted;
    // 仓库计数包含穿戴件。选择流派后该部位始终取最高品质。
    public readonly int[,,] stock=new int[2,6,6];
    public readonly int[] worn={-1,-1,-1,-1,-1,-1},temper=new int[6];
    readonly int[] strength=new int[6],suits=new int[2];
    readonly System.Random lootRandom;
    public int Pieces(int family)=>suits[family];
    public int Best(int family,int slot){
        for(int q=5;q>=0;q--)if(stock[family,slot,q]>0)return q;
        return -1;
    }
    public int Pair(int family,int slot){
        for(int q=4;q>=0;q--)if(stock[family,slot,q]>=2)return q;
        return -1;
    }
    public int Equipped(int slot)=>worn[slot]<0?-1:Best(worn[slot],slot);
    void RefreshItems(){
        suits[0]=suits[1]=0;
        for(int i=0;i<6;i++){
            strength[i]=Equipped(i)+1+temper[i];
            if(worn[i]>=0)suits[worn[i]]++;
        }
        life=Mathf.Min(life,MaxLife);
    }
    public bool Wear(int family,int slot){
        if(!campaign||Paused||Best(family,slot)<0)return false;
        worn[slot]=family;RefreshItems();return true;
    }
    public int TemperCost(int slot)=>30*(1<<temper[slot]);
    public bool Temper(int slot){
        if(!campaign||Paused||worn[slot]<0||temper[slot]>=5||!Pay(TemperCost(slot)))return false;
        temper[slot]++;RefreshItems();return true;
    }
    public static int MergeCost(int grade)=>5<<grade;
    public bool Merge(int family,int slot){
        int q=Pair(family,slot);
        if(!campaign||Paused||q<0||crystals<MergeCost(q))return false;
        crystals-=MergeCost(q);
        stock[family,slot,q]-=2;stock[family,slot,q+1]++;
        crafted++;RefreshItems();return true;
    }
    public static int Price(int grade)=>Prices[grade];
    static readonly int[] Prices={20,60,150,360,850,2000};
    public bool Buy(int family,int slot,int grade){
        if(!campaign||Paused||grade<0||grade>5||crystals<Price(grade))return false;
        crystals-=Price(grade);stock[family,slot,grade]++;RefreshItems();return true;
    }
    public bool Exchange(bool toCrystal){
        if(!campaign||Paused)return false;
        if(toCrystal){
            if(stones<100)return false;
            stones-=100;crystals+=10;
        }else{
            if(crystals<10)return false;
            crystals-=10;stones+=100;
        }
        return true;
    }
    public bool Mine(int tier){
        if(!campaign||Paused||!cave||elite!=null||mine==tier||tier<0||tier>2)return false;
        if(!unlocked[tier]){
            if(crystals<GemPrice[tier]){Announce("灵晶不足 · 按 I 打开商店兑换");return false;}
            crystals-=GemPrice[tier];unlocked[tier]=true;
        }
        mine=tier;treasure=false;ResetRoom();
        Announce($"{GemNames[tier]} · 每只 {GemYield[tier]} 灵晶");return true;
    }
    int trainingDrops;
    void Loot(Mob m){
        if(!campaign)return;
        if(cave&&m!=elite)trainingDrops++;
        if(m.gem>=0){crystals+=GemYield[m.gem];crystalKills++;}
        int q;
        if(m==elite)q=hidden?5:Mathf.Min(4,1+realm/2);
        else if(m.general)q=commanders+2;
        else if(!cave&&m!=boss&&lootRandom.Next(10)==0)q=lootRandom.Next(1+wave/3);
        else if(cave&&trainingDrops%100==0)q=lootRandom.Next(2);
        else return;
        int family=lootRandom.Next(2),slot=lootRandom.Next(6);
        stock[family,slot,q]++;found++;RefreshItems();
        string trophy=m.general?(m.archer?"穿云弦 + ":"玄铁甲片 + "):"";
        Announce($"获得 {trophy}{Qualities[q]}·{ItemNames[family,slot]}    I 装备");
    }
    public static string Stat(int slot,int value){
        switch(slot){
            case 0:return $"伤害 +{2*value}%";
            case 1:return $"减伤 +{2*value}%";
            case 2:return $"气血上限 +{8*value}";
            case 3:return $"移速 +{5*value}";
            case 4:return $"会心 +{value}%";
            default:return $"绝学伤害 +{5*value}%";
        }
    }
    public int DamageBonus=>2*strength[0]+(suits[0]>=2?8:0);
    public int Reduction=>2*strength[1]+(suits[1]>=2?8:0);
    public int ExtraLife=>8*strength[2]+(suits[1]>=4?50:0);
    public int CritChance=>strength[4]+(suits[0]>=4?10:0);
}
