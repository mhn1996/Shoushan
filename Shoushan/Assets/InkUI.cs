using UnityEngine;

public sealed partial class Game {
    static readonly Color Ivory=Hex("FFF4D9"), Soot=Hex("31281E"), Seal=Hex("9E3828");
    Texture2D paper,paintings,band,portrait;
    readonly Texture2D[] medallions=new Texture2D[4];
    void PrepareInk(){
        paper=Resources.Load<Texture2D>("InkPaper");
        paintings=Resources.Load<Texture2D>("ArtCards");
        portrait=Resources.Load<Texture2D>("SwordsmanStudy");
        // Source rectangles are normalized, measured from the top of the original sheet.
        medallions[0]=CutDiamond(portrait,new Rect(.097f,.107f,.19f,.3325f));
        for(int i=0;i<3;i++)
            medallions[i+1]=CutDiamond(paintings,new Rect(i/3f+.012f,.067f,.31f,.54f));
        band=new Texture2D(384,96,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
        for(int y=0;y<96;y++)for(int x=0;x<384;x++){
            float grain=Mathf.PerlinNoise(x*.035f,y*.42f);
            float edge=Mathf.Min(x,383-x)+grain*19-11;
            float alpha=Mathf.SmoothStep(0,1,edge/24)*Mathf.Clamp01((Mathf.Min(y,95-y)+grain*5-2)/4);
            band.SetPixel(x,y,new Color(1,1,1,alpha*(.88f+.11f*grain)));
        }
        band.Apply(false,true);
    }
    Texture2D CutDiamond(Texture2D src,Rect uv){
        const int n=160;
        var tex=new Texture2D(n,n,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
        var backing=Hex("C3AD83");
        for(int y=0;y<n;y++)for(int x=0;x<n;x++){
            float u=(x+.5f)/n,v=(y+.5f)/n;
            float d=Mathf.Abs(u-.5f)+Mathf.Abs(v-.5f);
            var px=src.GetPixelBilinear(uv.x+uv.width*u,1-uv.y-uv.height*(1-v));
            var color=d>.495f?Color.clear:d>.48f?Soot:d>.46f?Gold:d>.444f?Soot:Color.Lerp(backing,px,px.a);
            tex.SetPixel(x,y,color);
        }
        tex.Apply(true,true);return tex;
    }
    void ReleaseInk(){
        foreach(var t in medallions)if(t)Destroy(t);
        if(band)Destroy(band);
        if(route)Destroy(route);
    }
    void Diamond(int id,float x,float y,float side,bool active=true){
        GUI.color=active?Color.white:Hex("877F76");
        GUI.DrawTexture(new Rect(x-side/2,y-side/2,side,side),medallions[id]);
        GUI.color=Color.white;
    }
    void WashBand(float x,float y,float w,float h,bool danger=false){
        GUI.color=danger?Hex("72271D"):Hex("191C1A");
        GUI.DrawTexture(new Rect(x,y,w,h),band);GUI.color=Color.white;
    }
    void Gauge(float x,float y,float w,float h,float fill,Color body,Color tip){
        float length=w*Mathf.Clamp01(fill);
        Box(x,y,w,h,Hex("493C32"));Box(x,y,length,h,body);Box(x,y,length,1.5f,tip);
        Gem(new Vector2(x+length,y+h/2),h*.61f,tip);
    }
    static readonly Color Bronze=Hex("966E36"), Pine=Hex("23564F");
    void PaperPage(){
        GUI.DrawTexture(new Rect(0,0,960,540),paper,ScaleMode.ScaleAndCrop);
    }
    void Scroll(float x,float y,float w,float h){
        Box(x+4,y+6,w,h,new Color(0,0,0,.32f));
        Box(x-2,y-2,w+4,h+4,Soot);
        GUI.DrawTexture(new Rect(x,y,w,h),paper,ScaleMode.StretchToFill);
        Box(x+1,y+1,w-2,h-2,new Color(.995f,.966f,.882f,.45f));
        Box(x+4,y+4,w-8,1,Bronze);Box(x+4,y+h-5,w-8,1,Bronze);
        for(int i=0;i<2;i++){
            float u=x+i*w;
            Box(u-4,y-6,8,h+12,Soot);
            Box(u-2,y,2,h,Bronze);
            Box(u-5,y-6,10,5,Gold);Box(u-5,y+h+1,10,5,Gold);
        }
    }
    void InkPanel(float x,float y,float w,float h){
        Box(x+3,y+4,w,h,new Color(0,0,0,.22f));
        Box(x,y,w,h,Soot);Box(x+3,y+3,w-6,h-6,Bronze);
        Box(x+4,y+4,w-8,h-8,Hex("202421"));
        for(int side=0;side<2;side++){
            Gem(new Vector2(x+9+side*(w-18),y+9),5,Gold);
            Gem(new Vector2(x+9+side*(w-18),y+h-9),5,Gold);
        }
    }
    Texture2D route;
    // Rasterize the gameplay boundaries once. The pins use the same projection.
    static Vector2 Pin(Vector2 p)=>new Vector2(603+(p.x-480)*.49f,130+(p.y-245)*.39f);
    void DrawRoute(){
        const int w=254,h=352;
        if(!route){
            route=new Texture2D(w,h,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color32[w*h];
            for(int y=0;y<h;y++){
                float worldY=245+(y+103-130)/.39f;
                float left=Pin(new Vector2(Ridge.Edge(worldY,false),worldY)).x-476;
                float right=Pin(new Vector2(Ridge.Edge(worldY,true),worldY)).x-476;
                for(int x=0;x<w;x++){
                    float edge=Mathf.Min(x-left,right-x);
                    float noise=Mathf.PerlinNoise(x*.06f,y*.055f);
                    var c=Color.Lerp(Pine,Soot,noise);
                    c.a=edge<0?0:edge<2?.82f:.17f+.19f*noise+.28f*Mathf.Clamp01(1-edge/23);
                    pixels[(h-1-y)*w+x]=c;
                }
            }
            route.SetPixels32(pixels);route.Apply(false,true);
        }
        GUI.DrawTexture(new Rect(476,103,w,h),route);
    }
    static readonly Rect PageBack=new Rect(743,11,190,38);
    static readonly Rect ResultsExit=new Rect(324,443,312,48);
    void Heading(string title,string stamp,string close){
        PaperPage();
        Brush(32,7,148,31,title,Soot);
        Box(184,14,18,34,Seal);
        for(int i=0;i<2;i++)Brush(184,14+15*i,18,13,stamp[i].ToString(),Ivory);
        ActionRow(PageBack,close,Ivory);
    }
    void StudyFigure(float x,float y,float h){
        GUI.DrawTextureWithTexCoords(new Rect(x,y,h*.68f,h),portrait,new Rect(.037f,.106f,.308f,.80f));
    }
    void ActionRow(Rect rect,string label,Color tint,bool active=false){
        bool over=rect.Contains(Pointer);
        WashBand(rect.x,rect.y,rect.width,rect.height,active);
        if(over)Box(rect.x+18,rect.yMax-2,rect.width-36,1,Gold);
        Text(rect.x,rect.center.y-18,rect.width,label,16,over?Ivory:tint);
    }
    static Rect Card(int s)=>new Rect(95+s*263,81,244,380);
    static Rect LockButton(int s)=>new Rect(Card(s).x+15,419,214,32);
    static readonly Rect Reroll=new Rect(251,473,458,44);
    bool CardInput(Vector2 pointer){
        for(int s=0;s<3;s++){
            if(LockButton(s).Contains(pointer)){LockOffer(s);return true;}
            if(Card(s).Contains(pointer)&&pointer.y<419){run.Choose(s);return true;}
        }
        if(Reroll.Contains(pointer)){WashOffers();return true;}
        return false;
    }
    static readonly string[] Descriptions={"近身御剑 · 逐级增加剑数","远距轰击三名敌人","范围伤害 · 减速群妖"};
    void DrawCards(Defense g){
        StartCards(g);
        GUI.DrawTexture(new Rect(0,0,960,540),paper,ScaleMode.ScaleAndCrop);
        Brush(397,2,156,34,"参 悟",Soot);
        Box(529,14,17,29,Seal);
        Brush(529,12,17,12,"守",Ivory);Brush(529,25,17,12,"山",Ivory);
        Text(0,40,960,$"等级 {g.level}   ·   战局暂停   ·   按 1 / 2 / 3 选招   ·   每招保留最近四条",15,Soot);
        // Keep the three captions on one baseline, revealing more art on short rolls.
        int lines=0;
        for(int i=0;i<3;i++)lines=Mathf.Max(lines,g.offers[i].Count+(g.mods[i].Count>0?1:0));
        float dy=Mathf.Min(76,(5-lines)*21);
        for(int s=0;s<3;s++){
            Rect card=Card(s),lockKey=LockButton(s);
            float x=card.x;
            bool keep=g.locked==s,over=card.Contains(Pointer),lockHover=lockKey.Contains(Pointer);
            Box(x+3,86,244,380,new Color(.04f,.02f,0,.34f));
            if(keep||over)Box(x-3,78,250,386,keep?Seal:Hex("B88936"));
            // Keep the outer trim and bottom jade clasp. Extend the quiet paper under the art.
            float u=s/3f;
            GUI.DrawTextureWithTexCoords(card,paintings,new Rect(u,0,1f/3,1));
            Box(x+9,234+dy,226,213-dy,Hex("191919"));
            for(int i=0;i<18;i++)Box(x+9,198+dy+i*2,226,2,new Color(.098f,.098f,.098f,i/18f));
            Box(x+17,96,28,39,keep?Seal:Soot);
            Text(x+17,97,28,(s+1).ToString(),19,Gold);
            Text(x+8,216+dy,228,$"{Defense.Skills[s]}   {g.ranks[s]} → {g.ranks[s]+1}",21,Gold);
            Text(x+10,244+dy,224,Descriptions[s],14,Ivory);
            Box(x+28,283+dy,188,1,Hex("88704B"));Gem(new Vector2(x+122,283+dy),5,Gold);
            var mods=g.mods[s];var offer=g.offers[s];
            for(int i=0;i<offer.Count;i++){
                int id=offer[i],tier=g.offeredGrades[s,id];
                Text(x+12,283+dy+i*23,220,$"〔{"凡玄天"[tier]}〕{Defense.Traits[id]}  {Defense.Detail(id,tier)}",15,tier==2?Gold:tier==1?Jade:Ivory);
            }
            int drop=Mathf.Max(0,mods.Count+offer.Count-4);
            if(mods.Count>0){
                string old="";
                for(int i=0;i<mods.Count;i++)old+=(i<drop?"−":" ")+Defense.Traits[mods[i]]+" ";
                Text(x+11,380,222,old,14,drop>0?Hex("FFAE88"):Jade);
            }
            Box(lockKey.x,lockKey.y,lockKey.width,lockKey.height,keep?Seal:lockHover?Hex("486358"):Hex("293934"));
            Text(lockKey.x,417,lockKey.width,keep?$"已锁定 · {"ZXC"[s]} 解锁":$"{"ZXC"[s]}  锁定",15,keep||lockHover?Ivory:Gold);
            CardMotion(s,card,keep);
        }
        bool enough=g.stones>=Defense.WashCost;
        WashBand(Reroll.x,Reroll.y,Reroll.width,Reroll.height,!enough);
        Text(276,477,408,$"{(enough?"F  洗练未锁词条":"灵石不足")}    {Defense.WashCost} 灵石 / 次  ·  持有 {g.Balance}",16,Reroll.Contains(Pointer)?Gold:Ivory);
    }
}
