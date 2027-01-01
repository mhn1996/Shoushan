using UnityEngine;

public sealed partial class Game {
    // 边饰使用固定像素宽度，宽窄面板共用，避免拉伸图标。
    void Plate(float x,float y,float w,float h,Color accent){
        Box(x+2,y+3,w,h,new Color(0,0,0,.32f));
        Box(x,y,w,h,Hex("485758"));
        Box(x+1,y+1,w-2,h-2,Hex("0C202B"));
        Box(x+3,y+3,w-6,h-6,Hex("0B1824"));
        Box(x+4,y+4,w-8,Mathf.Min(34,h-8),new Color(.15f,.36f,.38f,.18f));
        for(int i=0;i<4;i++){
            bool right=(i&1)>0,bottom=i>1;
            Box(right?x+w-14:x,bottom?y+h-2:y,14,2,accent);
            Box(right?x+w-2:x,bottom?y+h-8:y,2,8,accent);
            Box(right?x+w-6:x+4,bottom?y+h-6:y+4,2,2,accent);
        }
    }
    static readonly Rect ArtButton=new Rect(803,456,139,35);
    void Status(Defense g,string place){
        int left=g.NextEvent-g.Seconds;
        WashBand(5,10,254,74);
        Diamond(0,49,47,75);
        Text(82,9,158,$"{Defense.Realms[g.realm]} {g.level}   气血 {g.life}/{g.MaxLife}",15,Ivory);
        Gauge(87,44,145,9,(float)g.life/g.MaxLife,Hex("BE4635"),Hex("FFBD84"));
        Gauge(87,58,138,6,(float)g.xp/g.Need,Hex("268E80"),Jade);
        WashBand(16,80,210,31);
        Text(19,77,204,$"灵石 {g.Balance}"+(g.campaign?$"   灵晶 {g.crystals}":""),15,Gold);
        if(g.cave&&g.elite==null&&g.Cost>0){
            WashBand(22,110,193,30);
            Text(22,107,193,g.Ready?$"G  {Defense.Realms[g.realm+1]}试炼":$"突破  {g.essence} / {g.Cost}",14,g.Ready?Gold:Jade);
        }
        WashBand(659,10,295,89);
        Text(673,9,225,$"{place} · {g.kills}击退",16,Gold);
        Text(673,34,225,$"{g.Seconds/60:00}:{g.Seconds%60:00} / {g.Duration/60:00}:00    妖潮 {Mathf.Min(g.wave,g.WaveCount)}/{g.WaveCount}",15,Ivory);
        Text(678,59,48,"阵眼",14,Gold);
        for(int i=0;i<12;i++)Gem(new Vector2(735+13*i,77),7,i>=g.hp?Hex("514443"):g.hp<=4?Hex("FF6E52"):Gold);
        var c=PauseKey.Contains(Pointer)?Ivory:Gold;
        Gem(PauseKey.center,25,c);Gem(PauseKey.center,22,Ink);
        Box(916,28,4,14,c);Box(926,28,4,14,c);
        if(g.field.Count==0&&left>12&&g.cave){
            WashBand(710,98,195,31);
            Text(710,95,195,$"{g.NextName}    {left/60:00}:{left%60:00}",14,left<=22?Gold:Ivory);
        }
        WashBand(354,457,252,77);
        for(int i=0;i<3;i++){
            int x=411+69*i;
            Diamond(i+1,x,489,58,g.ranks[i]>0);
            Text(x-31,503,62,g.ranks[i]>0?$"{Defense.Skills[i]} {g.ranks[i]}":"未悟",14,g.ranks[i]>0?Gold:Hex("B5ACA0"));
        }
        WashBand(789,454,166,70);
        string ready=g.artReady<=g.tick?"空格":$"{(g.artReady-g.tick)/30f:F1}秒";
        Text(ArtButton.x,ArtButton.y,ArtButton.width,g.campaign?$"{Defense.Arts[g.art]} {ready}":g.cave?"Q/E 换档":"F1  操作",15,g.campaign&&ArtButton.Contains(Pointer)?Ivory:Gold);
        Text(803,482,139,g.dash>0?$"闪避 {g.dash/30f:F1}秒":"Shift  闪避",14,g.dash>0?Ivory:Jade);
    }
    void Prompt(Defense g,string notice,bool urgent){
        bool danger=urgent||g.Warning;
        WashBand(6,472,343,48,danger);
        Text(28,478,299,notice,15,danger?Hex("FFE7C4"):Ivory);
    }
}
