using UnityEngine;
using System.IO;

public sealed partial class Game {
    enum Page { Title, Pause, Restart, Return, Quit }
    Page page;
    bool paused;
    int selected;
    Vector2 previousPointer;
    Texture landscape;
    Texture2D shade,glint;
    static readonly string[] MainLabels={"守山长局","快速守阵","操作指南","退出游戏"};
    static readonly string[] PauseLabels={"继续游戏","操作指南","重新开局","返回主菜单","退出游戏"};
    static readonly string[] Guide={
        "W A S D       移动        左 Shift       闪避",
        "T       往返洞府        Q       切换大小妖        E       盗灵妖",
        "G       突破试炼        B       淬锋        Tab       守山图",
        "1 / 2 / 3       参悟        Z / X / C       锁定        F       洗练",
        "J       绝学行囊        空格       施放        H       寻印或揭印",
        "I       炼器阁        7 / 8 / 9       灵晶档        V       修补阵眼",
        "F2       看景        左右键       旋转        Esc       暂停或返回"
    };
    static readonly Rect PauseKey=new Rect(903,15,40,40);
    static Vector2 Pointer{
        get{
            float k=Mathf.Min(Screen.width/960f,Screen.height/540f);
            return new Vector2(480+(Input.mousePosition.x-Screen.width*.5f)/k,270+(Screen.height*.5f-Input.mousePosition.y)/k);
        }
    }
    static bool Click(Rect r)=>Input.GetMouseButtonDown(0)&&r.Contains(Pointer);
    static bool Entered()=>Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)||Input.GetKeyDown(KeyCode.Space);
    public static void Preview(Texture2D image,string name){
        string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"..","..","Preview"));
        Directory.CreateDirectory(dir);
        File.WriteAllBytes(Path.Combine(dir,name+".png"),image.EncodeToPNG());
    }
    void SetupUI(){
        PrepareInk();
        landscape=Resources.Load<Texture>("TitleQwen");
        if(!landscape){
            var court=GameObject.Find("银杏峰/Courtyard");
            if(court)landscape=court.GetComponent<MeshRenderer>().sharedMaterial.GetTexture("_Sky");
        }
        shade=new Texture2D(128,1,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
        glint=new Texture2D(64,64,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
        for(int i=0;i<128;i++)shade.SetPixel(i,0,new Color(1,1,1,1-Mathf.SmoothStep(0,1,i/127f)));
        for(int x=0;x<64;x++)for(int y=0;y<64;y++){
            float r=new Vector2(x-31.5f,y-31.5f).magnitude/32;
            glint.SetPixel(x,y,new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-r),3)));
        }
        shade.Apply();glint.Apply();
    }
    void Glow(Vector2 p,float radius,Color tint){
        GUI.color=tint;GUI.DrawTexture(new Rect(p.x-radius,p.y-radius,radius*2,radius*2),glint);GUI.color=Color.white;
    }
    void Brush(float x,float y,float w,int size,string s,Color c){
        style.fontSize=size;style.normal.textColor=c;
        GUI.Label(new Rect(x,y,w,size*1.55f),s,style);
    }
    void MenuPage(Page target){
        bool modal=target>=Page.Restart;
        if(target==Page.Title)paused=false;
        page=target;selected=modal?1:0;previousPointer=Pointer;Cursor.visible=true;
    }
    void ResetGame(bool start,bool longMode){
        run=new Defense(System.Environment.TickCount,longMode);
        paused=walking=inspect=help=chart=journal=inventory=false;
        facing=2;slot=family=grade=0;clock=yaw=0;receipt="";
        playing=start;MenuPage(Page.Title);View(0,34);
    }
    void OpenPause(){
        paused=true;MenuPage(Page.Pause);
    }
    void OnApplicationFocus(bool focus){
        if(!focus&&!legacy&&!verifying)LoseFocus();
    }
    void LoseFocus(){
        if(playing&&!run.Done&&!paused)OpenPause();
        if(help&&(int)page<=(int)Page.Pause)help=false; // close only a help layer owned by the foreground window
    }
    Rect MenuRect(int i){
        if((int)page>=(int)Page.Restart)return new Rect(307+180*i,286,166,46);
        if(page==Page.Pause)return new Rect(336,166+i*52,288,44);
        return new Rect(81,218+i*53,270,44);
    }
    void SelectMenu(int i){
        if((int)page>=(int)Page.Restart){
            if(i==1)MenuPage(playing?Page.Pause:Page.Title);
            else if(page==Page.Quit)Application.Quit();
            else ResetGame(page==Page.Restart,run.campaign);
        }else if(page==Page.Title){
            if(i<2)ResetGame(true,i==0);
            else if(i==2)help=true;
            else MenuPage(Page.Quit);
        }else if(i==0)paused=false;
        else if(i==1)help=true;
        else MenuPage(i==2?Page.Restart:i==3?Page.Return:Page.Quit);
    }
    bool MenuInput(){
        bool esc=Input.GetKeyDown(KeyCode.Escape);
        if(!playing||paused){
            if(Input.GetKeyDown(KeyCode.Escape)&&(int)page>=(int)Page.Restart){SelectMenu(1);return true;}
            if(Entered()&&(int)page>=(int)Page.Restart){SelectMenu(selected);return true;}
        }
        if(help){
            if(esc||Input.GetKeyDown(KeyCode.F1)||Click(new Rect(320,421,320,49)))help=false;
            return true;

        }
        if(!playing||paused){
            if(esc){
                if((int)page>=(int)Page.Restart)SelectMenu(1);
                else if(paused)paused=false;
                else MenuPage(Page.Quit);
                return true;
            }
            if(Input.GetKeyDown(KeyCode.F1)&&(int)page<(int)Page.Restart){help=true;return true;}
            if(page==Page.Title&&Input.GetKeyDown(KeyCode.Alpha5)){SelectMenu(1);return true;}
            int n=page==Page.Title?4:page==Page.Pause?5:2;
            var pointer=Pointer;
            for(int i=0;i<n;i++){
                if(Click(MenuRect(i))){SelectMenu(i);return true;}
                if(pointer!=previousPointer&&MenuRect(i).Contains(pointer))selected=i;
            }
            previousPointer=pointer;
            if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.W))selected=(selected+n-1)%n;
            if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.S))selected=(selected+1)%n;
            if(Entered())SelectMenu(selected);
            return true;
        }
        if(esc||((inventory||journal||chart)&&Click(PageBack))){
            if(inventory||journal||chart)inventory=journal=chart=false;
            else if(inspect){inspect=false;yaw=0;View(0,34);}
            else if(run.Done)ResetGame(false,false);
            else OpenPause();
            return true;
        }
        if(inventory||journal||chart||inspect)return false;
        if(run.Done){
            if(Input.GetKeyDown(KeyCode.R)||Click(ResultsExit)||Entered()){ResetGame(false,false);return true;}
            return false;
        }
        if(Input.GetKeyDown(KeyCode.R)){OpenPause();MenuPage(Page.Restart);return true;}
        if(!run.Paused&&Click(PauseKey)){OpenPause();return true;}
        if(Input.GetMouseButtonDown(0)){
            for(int i=0;i<3;i++){
                if(run.reward&&Click(new Rect(63+284*i,188,266,190))){EquipRelic(i);return true;}
            }
            if(run.pick)return CardInput(Pointer);
            bool modal=help||inventory||journal||chart||inspect||run.pick||run.reward||run.Done;
            if(!modal&&run.campaign&&Click(ArtButton)){run.RequestArt();return true;}
            
        }
        return false;
    }
    void MenuRow(int i,string label,string tag){
        var r=MenuRect(i);bool on=selected==i;
        bool modal=page>=Page.Restart;
        Color tint=on?Ivory:page==Page.Title?Ivory:Soot;
        if(on){
            WashBand(r.x,r.y,r.width,r.height,page!=Page.Title);
            Box(r.x+20,r.yMax-2,r.width-40,1,Gold);
        }
        if(modal){Text(r.x,r.y+5,r.width,label,19,tint);return;}
        if(on){
            Gem(new Vector2(r.x+27,r.center.y),8,Gold);
            Gem(new Vector2(r.x+27,r.center.y),4,Seal);
        }
        style.alignment=TextAnchor.MiddleLeft;
        Text(r.x+44,r.y+4,r.width-46,label,20,tint);
        style.alignment=TextAnchor.MiddleRight;
        Text(r.x,r.y+4,r.width-18,tag,14,on?Gold:page==Page.Title?Hex("D8D7C5"):Pine);
        style.alignment=TextAnchor.MiddleCenter;
    }
    void MenuScreen(){
        if(!playing){
            var full=new Rect(0,0,960,540);
            if(landscape){
                GUI.DrawTexture(full,landscape,ScaleMode.ScaleAndCrop);
            }
            GUI.color=new Color(.014f,.055f,.1f,.96f);
            GUI.DrawTexture(new Rect(0,0,625,540),shade);GUI.color=Color.white;
            float time=Time.unscaledTime;
            for(int j=0;j<35;j++){
                float x=Mathf.Repeat(j*163+time*8,960),y=Mathf.Repeat(j*61-time*7,540);
                Glow(new Vector2(x,y),9,new Color(1,.7f,.23f,.48f));
                Gem(new Vector2(x,y),2,Gold);
            }
            for(int i=0;i<6;i++){
                var bird=new Vector2(332+Mathf.Repeat(75+time*7+i*24,111),111+Mathf.Sin(i*2.5f)*13+i*3);
                float wing=Mathf.Sin(time*2+i)*4;
                Line(bird,bird+new Vector2(-6,wing-2),1.3f,Ink);Line(bird,bird+new Vector2(5,wing-1),1.3f,Ink);
            }
            Brush(65,28,260,106,"守山",Hex("FFF0C9"));
            Box(310,85,25,58,Hex("A8392A"));
            for(int i=0;i<3;i++)Brush(310,85+i*17,25,15,"银杏峰"[i].ToString(),Color.white);
            Box(90,176,74,1,Gold);Gem(new Vector2(176,176),6,Gold);
            Text(192,158,135,"一 剑 守 山 门",15,Gold);
            for(int i=0;i<4;i++)MenuRow(i,MainLabels[i],i==0?"16 分钟":i==1?"5 分钟":i==2?"F1":"Esc");
            Text(46,468,340,"方向键选择  ·  空格确认  ·  鼠标点击",13,Hex("D8E4E4"));
        }else if(page==Page.Pause){
            Box(0,0,960,540,new Color(.01f,.035f,.06f,.67f));
            Scroll(292,62,376,416);
            Brush(292,78,376,35,"暂 歇",Soot);
            Text(292,120,376,$"{(run.campaign?"守山长局":"快速守阵")}    ·    {run.Seconds/60:00}:{run.Seconds%60:00}",15,Pine);
            for(int i=0;i<5;i++)MenuRow(i,PauseLabels[i],i==0?"Esc":i==1?"F1":"");
            WashBand(374,428,212,38);Text(374,429,212,"当前战局已暂停",14,Ivory);
        }
        if((int)page>=(int)Page.Restart){
            Box(0,0,960,540,new Color(.01f,.035f,.06f,.75f));
            Scroll(240,167,480,203);
            Text(240,191,480,page==Page.Restart?"重新开始本局？":page==Page.Quit?"退出游戏？":"返回主菜单？",24,Soot);
            Text(240,233,480,playing?"当前战局进度将丢失":"下次再会，守山人。",16,Seal);
            MenuRow(0,"确认","");MenuRow(1,"取消","");
        }
    }
    void Controls(){
        Box(0,0,960,540,new Color(.01f,.03f,.07f,.81f));
        Scroll(177,49,606,442);
        Brush(177,65,606,28,"行 诀",Soot);
        Text(177,114,606,"守住北侧阵眼，进入洞府修炼，妖潮来袭前及时回宗。",16,Pine);
        for(int i=0;i<Guide.Length;i++)Text(177,159+i*34,606,Guide[i],15,i==4||i==5?Seal:Soot);
        Text(177,390,606,"朱红两行为长局专属",14,Seal);
        ActionRow(new Rect(320,421,320,49),"Esc   /   返回",Ivory);
    }
}
