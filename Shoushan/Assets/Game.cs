using UnityEngine;
using System;
using System.Collections;

public sealed partial class Game : MonoBehaviour {
    Trial trial = new Trial();
    bool playing,legacy,inspect;
    float yaw;
    bool chart,verifying,reviewing,help;
    static readonly string[] Caves={"松隐洞","泉鸣洞","竹虚洞","云栖洞","霜华洞","月华洞"};
    BattleProjection battle;
    void LateUpdate(){
        if(!legacy&&!verifying)Time.timeScale=playing&&(paused||chart||journal||inventory||inspect||help||run.Paused)?0:1;
        if(display && Screen.width>0 && Screen.height>0){
            display.GetComponent<Camera>().orthographicSize=.5f*Mathf.Max(1,(16f/9)*Screen.height/Screen.width);
            int unit=Mathf.Max(1,Mathf.Min(Screen.width/16,Screen.height/9));
            if(world.width!=unit*16){
                world.Release();
                world.width=unit*16;world.height=unit*9;
                world.Create();
                lens.SetTexture("_SceneDepth",world,UnityEngine.Rendering.RenderTextureSubElement.Depth);
            }
        }
        if(actors)actors.gameObject.SetActive(!inspect);
        if(legacy)return;
        if(inspect){lens.SetVector("_Hero",new Vector4(-1,-1,0,0));return;}
        PlaceCamera();
        var body=battle.Ground(run.hero,run.cave,battle.Landing(run.hero,run.cave))+Vector3.up*.6f;
        battle.TryView(body,out var vp);
        lens.SetVector("_Hero",new Vector4(vp.x,vp.y,0,0));
        actors.Render(run,walking,facing,!classicFx);
    }
    void Chart(){
        Heading("守山图","银杏","Tab  /  返回");
        Text(247,13,440,"北守山门   ·   南御妖潮   ·   东入洞府",17,Soot);
        InkPanel(35,77,389,399);
        Diamond(0,95,135,77);
        Text(133,97,258,$"{Defense.Realms[run.realm]} {run.level}  ·  灵石 {run.Balance}",19,Gold);
        Text(133,132,258,$"淬锋 {run.forge} 层  ·  全招伤害 +{run.forge*8}%",15,Jade);
        Text(48,177,363,$"流光剑 +{run.gear[0]}   玄鳞甲 +{run.gear[1]}   踏云靴 +{run.gear[2]}",16,Ivory);
        Box(60,220,339,1,Bronze);
        for(int s=0;s<3;s++){
            string traits="";
            foreach(int id in run.mods[s])traits+=$" {"凡玄天"[run.grades[s,id]]}·{Defense.Traits[id]}";
            int y=259+s*63;
            Diamond(s+1,90,y,54,run.ranks[s]>0);
            Text(119,y-34,267,$"{Defense.Skills[s]}  {run.ranks[s]}",17,Gold);
            Text(119,y-9,267,traits==""?"尚无词条":traits,14,Jade);
        }
        Text(43,424,373,"白点为当前位置   ·   T 往返松隐洞",15,Ivory);
        DrawRoute();
        var home=Pin(Defense.Home);var spawn=Pin(Ridge.Spawn);
        Line(home,spawn,2,Bronze);
        Gem(home,16,Pine);Gem(spawn,16,Seal);
        WashBand(525,66,156,35);Text(525,65,156,"山门阵眼",17,Gold);
        WashBand(520,460,156,35,true);Text(520,459,156,"妖潮入口",17,Ivory);
        foreach(var enemy in run.field)if(run.tick>=enemy.entry)Gem(Pin(enemy.pos),7,Seal);
        for(int i=0;i<6;i++){
            var p=Pin(Ridge.Project(11632,Ridge.Rooms[i]));
            WashBand(p.x-60,p.y-20,120,40,i==0);
            Text(p.x-58,p.y-18,116,Caves[i],16,i==0?Gold:Hex("C6C4B6"));
        }
        var here=Pin(run.cave?Ridge.Project(10500,1712):run.hero);
        Gem(here,13,Soot);Gem(here,9,Color.white);
    }
    void PlaceCamera(){
        float lead=run.campaign?112*Mathf.SmoothStep(0,1,Mathf.InverseLerp(350,610,run.hero.y)):0;
        float scroll=Mathf.Clamp(run.hero.y-348+lead,0,735);
        var pivot=Vector3.back*(1.45f+scroll*BattleProjection.Pixel);
        if(run.cave){
            // Keep the playable corners clear of the HUD without tracking every small step.
            float x=run.hero.x-480,y=run.hero.y-270;
            pivot=Vector3.right*(60+(x-Mathf.Clamp(x,-300,300))/32)
                +Vector3.back*((y-Mathf.Clamp(y,-78,140))*BattleProjection.Pixel);
        }
        transform.rotation=Quaternion.Euler(inspect?displayTilt:34,inspect?yaw:0,0);
        transform.position=pivot-transform.forward*38;
    }
    float displayTilt=34;
    void View(float angle,float tilt){
        yaw=angle;displayTilt=tilt;
        PlaceCamera();
    }
    Defense run=new Defense(Environment.TickCount);
    float clock;
    Font font;
    Actors actors;
    bool walking;
    int facing=2;
    RenderTexture world;
    Material lens;
    Texture2D skills,gearIcons;
    // 两张图均从左上角逐行编号。技能原画每列较高，裁去上下留白。
    void GearIcon(int id,float x,float y,float side){
        var uv=new Rect((id%4)/4f,(2-id/4)/3f,1f/4,1f/3);
        GUI.DrawTextureWithTexCoords(new Rect(x,y,side,side),gearIcons,uv);
    }
    void SkillIcon(int s,float x,float y,float size){
        GUI.DrawTextureWithTexCoords(new Rect(x,y,size,size),skills,new Rect(s/3f,.08f,1f/3,.84f));
    }
    GameObject display;
    // 世界单独成像，近远景柔化不会作用于像素人物、攻击提示和文字。
    void SetupLens(){
        skills=Resources.Load<Texture2D>("SkillsQwen");
        gearIcons=Resources.Load<Texture2D>("GearQwen");
        var scene=GetComponent<Camera>();
        scene.orthographic=false;scene.fieldOfView=22;scene.aspect=16f/9;
        world=new RenderTexture(1600,900,24,RenderTextureFormat.ARGB32){
            name="山景",useMipMap=true,autoGenerateMips=true,filterMode=FilterMode.Trilinear
        };
        scene.targetTexture=world;
        scene.cullingMask&=~(1<<30);
        display=new GameObject("画面合成");
        var screen=display.AddComponent<Camera>();
        screen.depth=scene.depth+1;
        screen.cullingMask=1<<30;
        screen.orthographic=true;screen.orthographicSize=.5f;
        screen.clearFlags=CameraClearFlags.SolidColor;screen.backgroundColor=Color.black;
        var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(quad.GetComponent<Collider>());
        quad.layer=30;
        quad.transform.SetParent(display.transform,false);
        quad.transform.localPosition=Vector3.forward;
        quad.transform.localScale=new Vector3(16f/9,1,1);
        lens=new Material(Resources.Load<Shader>("Lens")){mainTexture=world};
        lens.SetTexture("_SceneDepth",world,UnityEngine.Rendering.RenderTextureSubElement.Depth);
        lens.SetFloat("_Near",scene.nearClipPlane);
        lens.SetFloat("_Far",scene.farClipPlane);
        quad.GetComponent<Renderer>().sharedMaterial=lens;
    }
    public void OnDestroy(){
        if(world){GetComponent<Camera>().targetTexture=null;Destroy(world);}
        Destroy(display);Destroy(lens);
        if(actors)Destroy(actors.gameObject);

        Destroy(strikeFrames);Destroy(frostFrames);
        ReleaseInk();
        Destroy(font);Destroy(shade);Destroy(glint);Time.timeScale=1;
    }
    void DashWithTrail(Vector2 dir){
        var origin=run.hero;
        run.Dash(dir);
        if(run.hero!=origin)actors.StartTrail(run,origin);
    }
    void Thunder(Vector2 foot,int remaining){
        float fade=remaining/6f;
        float sign=Mathf.Sin(foot.x*1.5f)>0?1:-1;
        if(!battle.TryGround(foot,run.cave,battle.Landing(foot,run.cave),out var p))return;
        float scale=Mathf.Max(.45f,battle.GroundScale(foot,run.cave));
        var top=p+new Vector2(15*sign,-80)*scale;
        var bend=p+new Vector2(-8*sign,-37)*scale;
        var fork=p+new Vector2(9*sign,-42)*scale;
        Glow(p,35*scale,new Color(1,.65f,.12f,.75f*fade));
        for(int i=0;i<3;i++){
            Color c=i==0?new Color(.69f,.31f,1,.34f*fade):i==1?new Color(1,.65f,.1f,fade):new Color(1,1,.9f,fade);
            float w=(i==0?10:i==1?5:2)*Mathf.Sqrt(fade);
            Line(top,bend,w,c);Line(bend,fork,w,c);Line(fork,p,w,c);
        }
        var spur=bend+new Vector2(-10*sign,3)*scale;
        Line(bend,spur,1.5f,new Color(1,.86f,.38f,fade));
        Line(spur,p+new Vector2(-12*sign,-13)*scale,1,new Color(1,.86f,.38f,fade));
        Gem(p,10*fade,Color.white);
    }
    void Frost(Vector2 origin,int remaining){
        if(!battle.TryGround(origin,run.cave,battle.Landing(origin,run.cave),out var p))return;
        float fade=remaining/6f,r=19-8*fade,scale=Mathf.Max(.5f,battle.GroundScale(origin,run.cave));
        Glow(p,30*scale,new Color(.12f,.68f,1,.73f*fade));
        var ice=new Color(.63f,.94f,1,fade);Vector2 tip=Vector2.zero;
        for(int i=0;i<6;i++){
            float a=i*Mathf.PI/3;
            var d=new Vector2(Mathf.Sin(a),Mathf.Cos(a)*.74f)*r;
            bool onScreen=battle.TryGround(origin+d,run.cave,battle.Landing(origin+d,run.cave),out tip);
            Line(p,onScreen?tip:p,1.6f,ice);
            if(onScreen)Gem(tip,4*fade,ice);
        }
    }
    void FlyingSword(Vector2 start,Vector2 end,float t){
        var a0=start-Vector2.up*26;var b0=end-Vector2.up*9;
        Vector2 dir=(b0-a0).normalized,normal=new Vector2(-dir.y,dir.x);
        if(!battle.TryGround(start,run.cave,battle.Landing(start,run.cave),out var aWorld)||!battle.TryGround(end,run.cave,battle.Landing(end,run.cave),out var bWorld))return;
        float depth=Mathf.Min(battle.GroundScale(start,run.cave),battle.GroundScale(end,run.cave));
        // Only the visual origin follows the casting pose, never the hit target.
        int frame=actors?actors.HeroFrame:-1;
        int key=frame%HeroMotion.Stride;
        if(key>=HeroMotion.Cast&&key<HeroMotion.Dash){
            aWorld+=HeroMotion.Launch(frame)*(SwordImmortal.Scale*battle.GroundScale(start,run.cave));
            dir=(bWorld-aWorld).normalized;
            normal=new Vector2(dir.y,-dir.x);
        }
        if(!classicFx){
            foreach(var hit in run.impacts){
                if(hit.skill!=0||hit.point!=end)continue;
                bWorld-=Vector2.up*(hit.elevation*battle.GroundScale(end,run.cave));
                break;
            }
            dir=(bWorld-aWorld).normalized;
            normal=new Vector2(dir.y,-dir.x);
        }
        float height=Mathf.Min(26,14*depth);
        Vector2 Flight(float u)=>Vector2.Lerp(aWorld,bWorld,u)+normal*(Mathf.Sin(u*Mathf.PI)*height);
        Vector2 tip=Flight(t);
        for(int j=1;j<=5;j++){
            var a=Flight(t*(j-1)/5);
            var b=Flight(t*j/5);
            float tail=classicFx?1:Mathf.Lerp(.12f,1,j/5f);
            Line(a,b,6*tail,new Color(.14f,.97f,.76f,.13f*tail));
            Line(a,b,1.4f,new Color(.6f,1,.9f,j*.15f));
        }
        var axis=(tip-Flight(Mathf.Max(0,t-.08f))).normalized;
        float blade=Mathf.Lerp(16,24,Mathf.Clamp01(battle.GroundScale(end,run.cave)/1.8f));
        var hilt=tip-axis*blade;var cross=new Vector2(-axis.y,axis.x);
        Line(hilt-axis*6,hilt,3,Gold);
        Line(hilt,tip,Mathf.Max(3.5f,5*depth),Jade);Line(hilt,tip,Mathf.Max(1.5f,2*depth),Color.white);
        Line(hilt-cross*5,hilt+cross*5,2,Gold);
        if(classicFx&&t>.85f)for(int j=0;j<6;j++){
            float a=j*Mathf.PI/3;
            var ray=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*battle.GroundScale(end,run.cave);
            Line(bWorld+ray*6,bWorld+ray*14,1.5f,Gold);
        }
    }
    GUIStyle style;
    static readonly Color Gold=Hex("FFDA91"), Jade=Hex("87EBCF"), Violet=Hex("C28CE9"), Ink=Hex("0B1C24");
    static Color Hex(string s){ColorUtility.TryParseHtmlString("#"+s,out var color);return color;}
    static bool Flag(string key)=>Array.IndexOf(Environment.GetCommandLineArgs(),key)>=0;
    IEnumerator Start(){
        Application.targetFrameRate=60;
        legacy=Flag("-m0");
        if(!legacy){
            SetupLens();SetupUI();SetupEffects();actors=new GameObject("角色").AddComponent<Actors>();battle=actors.gameObject.AddComponent<BattleProjection>();battle.Attach(GetComponent<Camera>());actors.Attach(battle);
        }
        font=Font.CreateDynamicFontFromOSFont(new[]{"KaiTi","STKaiti","Kaiti SC","SimSun"},96);
        if(Flag("-reviewFX")&&!legacy){
            reviewing=true;Application.runInBackground=true;
            yield return null;yield return ReviewEffects();
            if(!reviewFailed)Debug.Log("Effects review PASS");
            Application.Quit(reviewFailed?1:0);yield break;
        }
        if(Flag("-reviewHeroC")&&!legacy){
            reviewing=true;Application.runInBackground=true;
            yield return null;yield return ReviewHero();
            if(!reviewFailed)Debug.Log("Hero C review PASS");
            Application.Quit(reviewFailed?1:0);yield break;
        }
        if(Flag("-review")&&!legacy){
            reviewing=true;yield return null;yield return Review();
            if(!reviewFailed)Debug.Log("Review PASS 34");Application.Quit(reviewFailed?1:0);yield break;
        }
        if(Flag("-verify")){
            verifying=true;
            Application.runInBackground=true;
            Trial.Verify();
            playing=true;
            if(!legacy){
                playing=false;
                CheckMenus();playing=false;MenuPage(Page.Title);
                yield return null;
                yield return Capture("modes");
                ResetGame(false,false);SelectMenu(1);
                inspect=true;View(0,34);yield return Capture("court");
                View(24,32);yield return Capture("side");inspect=false;View(0,34);

                SelectMenu(0);OpenPause();
                yield return Capture("pause");
                MenuPage(Page.Return);
                yield return Capture("confirm");
                SelectMenu(1);
                help=true;yield return Capture("guide");help=false;
                if(!paused||page!=Page.Pause)Debug.LogError("Cancel failed");
                SelectMenu(0);
                if(paused||!playing||!run.campaign)Debug.LogError("Resume failed");
                ResetGame(false,false);SelectMenu(1);
                if(!playing||run.campaign)Debug.LogError("Quick start failed");
                actors.ExportDirections();
                var start=run.hero;
                run.hero=Defense.Home;
                yield return null;
                yield return Capture("altar");
                run.hero=new Vector2(480,695);
                yield return null;
                yield return Capture("pine");
                run.hero=start;
                run.Travel();
                var entry=run.hero;
                run.hero=new Vector2(35,103);
                yield return null;
                yield return Capture("edge");
                run.hero=entry;
                var originalRun=run;
                run=new Defense(17){stones=25};run.Travel();run.ToggleTreasure();
                for(int i=0;i<45;i++)run.Step(Vector2.zero);
                yield return null;
                yield return Capture("treasure");
                run.ToggleTreasure();run.Switch();run.Step(Vector2.zero);
                yield return null;
                yield return Capture("bats");
                run.essence=10;run.ranks[0]=3;
                if(!run.Challenge())throw new Exception("Challenge setup");
                for(int i=0;i<43;i++)run.Step(Vector2.zero);
                yield return null;
                yield return Capture("elite");
                run.Dash(Vector2.right);
                for(int i=0;i<18;i++)run.Step(Vector2.zero);
                yield return null;
                yield return Capture("slam");
                for(int i=0;i<600&&run.elite!=null&&!run.Done;i++)run.Step(Vector2.zero);
                if(!run.reward)throw new Exception("No breakthrough");
                yield return null;
                yield return Capture("relics");
                run.Equip(0);
                run=new Defense(23,true){stones=25};
                run.Travel();run.Switch();
                run.ranks[1]=run.ranks[2]=1;
                for(int i=0;i<90&&!run.fx.Exists(f=>f.skill==2);i++)run.Step(Vector2.zero);
                if(!run.fx.Exists(f=>f.skill==1)||!run.fx.Exists(f=>f.skill==2))
                    throw new Exception("Missing lightning or frost cast");
                run.Step(Vector2.zero);
                yield return null;yield return Capture("effects");
                run.art=2;run.RequestArt();run.Step(Vector2.zero);
                if(!run.fx.Exists(f=>f.skill==6))throw new Exception("Missing shadow blades");
                for(int i=0;i<6;i++)run.Step(Vector2.zero);
                yield return null;yield return Capture("arts");
                DashWithTrail(Vector2.right);
                yield return null;yield return Capture("dash");
                run=originalRun;
            }
            for(int i=0;i<60;i++){
                if(legacy){trial.Step(Vector2.zero);trial.Step(Vector2.zero);}
                else run.Step(Vector2.zero);
            }
            yield return null;
            if(!legacy){chart=true;yield return Capture("retreat-map");chart=false;}
            yield return Capture(legacy?"m0":"check");

            if(!legacy){
                while(!run.pick&&!run.Done)run.Step(Vector2.zero);
                yield return Capture("cards");
                run.Lock(0);run.Wash();
                yield return Capture("wash");
                if(Flag("-captureAll")){
                    var original=run;
                    run=new Defense(53){stones=5000,xp=999};
                    run.Step(Vector2.zero);
                    for(int i=0;i<200&&run.offers[0].Count<4;i++)run.Wash();
                    if(!run.pick||run.offers[0].Count!=4)throw new Exception("Four-trait sample failed");
                    yield return Capture("cards-full");
                    run=original;
                }
                run.Choose(0);
                run.Travel();
                while(run.Seconds<82&&!run.Done){
                    if(run.pick)run.Choose(0);
                    run.Step(Vector2.zero);
                }
                yield return Capture("wave");
                for(int i=0;i<90&&!run.Done;i++){
                    if(run.pick)run.Choose(0);
                    run.Step(Vector2.zero);
                    if(run.fx.Exists(e=>e.skill==0 && e.until-run.tick==2))break;
                }
                if(!run.fx.Exists(e=>e.skill==0))Debug.LogError("Missing sword on capture frame");
                yield return Capture("sword");
                chart=true;yield return Capture("ridge");chart=false;
                run.hero=Ridge.Spawn;
                yield return null;
                yield return Capture("pass");
                run=new Defense(1,true);
                foreach(int at in new[]{403,803,906,913,960}){
                    for(int n=0;n<30000&&run.Seconds<at&&!run.Done;n++)CampaignCheck.InputStep(run,0);
                    yield return null;
                    yield return Capture(at==403?"raid":at==803?"raid2":at==906?"finale":at==913?"rage":"results");
                }
                if(!run.won)Debug.LogError("Campaign capture failed");
                if(Flag("-captureAll")){
                    run=new Defense(12);
                    run.Travel();
                    for(int n=0;n<10000&&!run.Done;n++){
                        if(run.pick)run.Choose(0);
                        run.Step(Vector2.zero);
                    }
                    if(!run.Done||run.won)throw new Exception("Defeat sample failed");
                    yield return Capture("defeat");
                }
                run=new Defense(1,true);
                bool seenSeal=false,seenBag=false,seenBoss=false;
                for(int n=0;n<30000&&!run.Done;n++){
                    CampaignCheck.InputStep(run,0,true);
                    if(run.Seeking&&!seenSeal&&run.seals==1&&run.hero.y>548){
                        seenSeal=true;yield return null;yield return Capture("seals");
                    }
                    if(run.CanFuse&&!seenBag){
                        seenBag=true;journal=true;yield return null;yield return Capture("journal");journal=false;
                    }
                    if(run.hidden&&run.Hollow&&run.slamTick-run.tick==15&&!seenBoss){
                        seenBoss=true;yield return null;yield return Capture("secret");
                    }
                }
                if(!seenSeal||!seenBag||!seenBoss||!run.vanquished||!run.won)Debug.LogError("Secret capture failed");
                yield return null;yield return Capture("secret-results");
                run=new Defense(1,true);
                int seenTier=-1;
                for(int n=0;n<30000&&!run.Done&&run.crafted==0;n++){
                    CampaignCheck.WorkshopStep(run);
                    if(run.mine>seenTier){
                        seenTier=run.mine;yield return null;yield return Capture("crystal"+seenTier);
                    }
                }
                inventory=true;grade=2;yield return null;yield return Capture("workshop");inventory=false;
                if(seenTier!=2||run.crafted==0)Debug.LogError("Workshop capture failed");
            }
            Debug.Log("Player PASS "+UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline);
            Application.Quit();
        }
    }
    IEnumerator Capture(string filename){
        yield return new WaitForEndOfFrame();
        if(!reviewing&&!Flag("-captureAll")&&filename!="modes"&&filename!="pause"&&filename!="sword"&&filename!="check"&&filename!="arts"&&filename!="effects")yield break;
        var image=ScreenCapture.CaptureScreenshotAsTexture();
        Preview(image,filename);
        Destroy(image);
    }
    static int Held(KeyCode k)=>Input.GetKey(k)?1:0;
    void Update(){
        if(verifying||reviewing)return;
        if(!legacy&&MenuInput())return;
        if(legacy&&Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
        if(!legacy&&playing&&run.campaign&&!run.Paused&&!journal&&!help&&!inspect&&!chart&&Input.GetKeyDown(KeyCode.I)){
            inventory=!inventory;receipt="";return;
        }
        if(inventory){InventoryInput();return;}
        if(!legacy&&playing&&run.campaign&&!run.Paused&&!help&&!inspect&&!chart&&Input.GetKeyDown(KeyCode.J)){
            journal=!journal;return;
        }
        if(journal){JournalInput();return;}
        if(!legacy&&!inspect&&!chart&&Input.GetKeyDown(KeyCode.F1))help=!help;
        if(help)return;
        if(!legacy&&!inspect&&Input.GetKeyDown(KeyCode.Tab))chart=!chart;
        if(chart)return;
        if(!legacy&&Input.GetKeyDown(KeyCode.F2)){
            inspect=!inspect;yaw=0;View(0,34);
        }
        if(inspect){
            if(!Flag("-verify")){
                yaw=Mathf.Clamp(yaw+(Held(KeyCode.RightArrow)-Held(KeyCode.LeftArrow))*Time.unscaledDeltaTime*28,-32,32);
                View(yaw,34-Mathf.Abs(yaw)*.15f);
            }
            return;
        }
        if(legacy&&Input.GetKeyDown(KeyCode.R)){trial=new Trial();playing=false;clock=0;}
        if(legacy&&Input.GetKeyDown(KeyCode.Space))playing=true;
        var dir=new Vector2(Held(KeyCode.D)-Held(KeyCode.A),Held(KeyCode.S)-Held(KeyCode.W));
        if(!playing) return;
        if(!legacy){
            if(run.Done)return;
            if(run.reward){
                if(Input.GetKeyDown(KeyCode.Alpha1))EquipRelic(0);
                else if(Input.GetKeyDown(KeyCode.Alpha2))EquipRelic(1);
                else if(Input.GetKeyDown(KeyCode.Alpha3))EquipRelic(2);
                return;
            }
            if(run.pick){
                if(Input.GetKeyDown(KeyCode.Z))LockOffer(0);
                else if(Input.GetKeyDown(KeyCode.X))LockOffer(1);
                else if(Input.GetKeyDown(KeyCode.C))LockOffer(2);
                else if(Input.GetKeyDown(KeyCode.F))WashOffers();
                else if(Input.GetKeyDown(KeyCode.Alpha1))run.Choose(0);
                else if(Input.GetKeyDown(KeyCode.Alpha2))run.Choose(1);
                else if(Input.GetKeyDown(KeyCode.Alpha3))run.Choose(2);
                return;
            }
            walking=dir!=Vector2.zero;
            if(walking)facing=Actors.Direction(dir);
            if(Input.GetKeyDown(KeyCode.T))run.Travel();
            if(Input.GetKeyDown(KeyCode.Space))run.RequestArt();
            if(Input.GetKeyDown(KeyCode.H))run.Venture();
            else if(Input.GetKeyDown(KeyCode.G))run.Challenge();
            else if(Input.GetKeyDown(KeyCode.Q))run.Switch();
            else if(Input.GetKeyDown(KeyCode.E))run.ToggleTreasure();
            if(Input.GetKeyDown(KeyCode.Alpha7))run.Mine(0);
            else if(Input.GetKeyDown(KeyCode.Alpha8))run.Mine(1);
            else if(Input.GetKeyDown(KeyCode.Alpha9))run.Mine(2);
            if(Input.GetKeyDown(KeyCode.B))ForgeBlade();
            if(Input.GetKeyDown(KeyCode.V))run.Repair();
            if(Input.GetKeyDown(KeyCode.LeftShift))DashWithTrail(dir);
            AdvanceBattle(dir,Time.deltaTime);
            return;
        }
        clock+=Time.deltaTime;
        while(clock>=1f/60&&!trial.Done){trial.Step(dir);clock-=1f/60;}
    }
    void AdvanceBattle(Vector2 dir,float elapsed){
        if(!playing||paused||run.Paused||inventory||journal||chart||inspect||help)return;
        clock+=elapsed;
        while(clock>=1f/30){
            run.Step(dir);clock-=1f/30;
            if(run.Paused){clock=0;break;}
        }
    }
    void Box(float x,float y,float w,float h,Color c){
        GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    readonly GUIContent labelContent=new GUIContent();
    void Text(float x,float y,float w,string s,int size,Color color){
        style.fontSize=Mathf.Max(14,size);style.normal.textColor=color;
        labelContent.text=s;
        float width=style.CalcSize(labelContent).x;
        if(width>w)style.fontSize=Mathf.Max(11,Mathf.FloorToInt(style.fontSize*w/width));
        GUI.Label(new Rect(x,y,w,36),labelContent,style);
    }
    void Line(Vector2 a,Vector2 b,float width,Color c){
        var m=GUI.matrix;
        GUI.matrix=m*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Vector2.SignedAngle(Vector2.right,b-a)),Vector3.one);
        Box(0,-width/2,(a-b).magnitude,width,c);GUI.matrix=m;
    }
    void Gem(Vector2 p,float size,Color c){
        var m=GUI.matrix;GUI.matrix=m*Matrix4x4.TRS(p,Quaternion.Euler(0,0,45),Vector3.one);
        Box(-size/2,-size/2,size,size,c);GUI.matrix=m;
    }
    void Ring(Vector2 p,float r,Color c){
        Vector2 prev=p+Vector2.right*r;
        for(int i=1;i<=48;i++){
            float a=i*Mathf.PI/24;
            var next=p+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*r;
            Line(prev,next,1.5f,c);prev=next;
        }
    }
    void WorldRing(Vector2 center,float radius,Color color,bool cave,float thickness=1.7f){
        Vector2 before=Vector2.zero;bool wasSample=false;
        for(int i=0;i<=56;i++){
            float a=(i%56)*Mathf.PI*2f/56;
            Vector2 q=center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius;
            bool ok=battle.TryGround(q,cave,battle.Landing(q,cave),out Vector2 now);
            if(ok&&wasSample)Line(before,now,thickness,color);
            before=now;wasSample=ok;
        }
    }
    Vector2 WorldPoint(Vector2 q,bool cave)=>battle.TryGround(q,cave,battle.Landing(q,cave),out Vector2 result)?result:Vector2.zero;
    void Ground(Vector2 home){
        Box(0,0,960,540,Ink);
        Box(0,62,960,407,Hex("18383B"));
        for(int i=0;i<3;i++) Line(new Vector2(130+350*i,74),home,26,Hex("254747"));
        for(int i=0;i<38;i++){
            var p=new Vector2(15+i*127%930,105+i*173%334);
            if(Mathf.Abs(p.x-480)<300) continue;
            Gem(p,19,Hex("102C30"));Gem(p-Vector2.up*10,14,i%4==0?Gold:Hex("406256"));
        }
        Ring(home,32,Gold);Ring(home,39,Gold);Gem(home,19,Gold);
    }
    void Hero(Vector2 p,float radius){
        Ring(p,radius,new Color(.5f,1,.85f,.36f));
        Gem(p,19,Color.white);Box(p.x-6,p.y-16,12,10,Ink);
        Line(p+new Vector2(8,7),p+new Vector2(23,-18),3,Jade);
    }
    void Frame(float x,float y,float w,float h){
        Plate(x,y,w,h,Gold);
        Gem(new Vector2(x+w/2,y+2),5,Gold);
    }
    void Panel(string title,string subtitle){
        Frame(162,178,636,141);
        Text(162,203,636,title,26,Gold);Text(162,258,636,subtitle,17,Jade);
    }
    void OnGUI(){
        if((inspect&&!paused)||Event.current.type!=EventType.Repaint) return;
        if(style==null) style=new GUIStyle(GUI.skin.label){font=font,wordWrap=false,alignment=TextAnchor.MiddleCenter};
        float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
        GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width/2f-480*scale,Screen.height/2f-270*scale),Quaternion.identity,Vector3.one*scale);
        if(reviewing&&lens.GetFloat("_DepthMode")>.5f)return;
        if(battle&&battle.debug){
            Gem(battle.Surface(run.hero,run.cave),12,Gold);
            actors.LastSole(run,out var sole);Gem(sole,6,Seal);
            foreach(var m in run.Active)if(m.entry<=run.tick)Gem(battle.Surface(m.pos,run.cave),5,Jade);
        }
        if(!legacy&&(!playing||paused)){MenuScreen();if(help)Controls();return;}
        if(help){Controls();return;}
        if(inventory){Workshop();return;}
        if(journal){Journal();return;}
        if(chart){Chart();return;}
        if(!legacy){
            DrawDefense();return;
        }
        Ground(Trial.Home);
        foreach(var p in trial.mobs) Gem(p,16,Violet);
        Hero(trial.hero,152);
        if(trial.shot>.6f) Line(trial.hero,trial.aim,3,Jade);
        Text(0,12,960,$"守 山    /    山门试炼             击退 {trial.kills}             阵眼 {trial.hp} / 8",21,Gold);
        Text(0,482,960,"WASD 移动     ·     圈内自动出剑     ·     R 重开     ·     Esc 退出",17,Jade);
        if(!playing) Panel("守住阵眼，抵御三波妖潮","按空格开始");
        if(trial.Done) Panel(trial.hp>0?"山门无恙":"阵眼已破","按 R 重开");
    }
    void DrawDefense(){
        SyncMotion();
        var g=run;
        var danger=Hex("FF8868");
        foreach(var e in g.fx){
            if(e.until<=g.tick)continue;
            if(e.skill>=4)ArtEffect(e.skill,e.from,e.to,e.until-g.tick);
            if(e.skill==0)FlyingSword(e.from,e.to,(7+g.tick-e.until)/6f);
            if(classicFx&&e.skill==1)Thunder(e.to,e.until-g.tick);
            if(classicFx&&e.skill==2)Frost(e.to,e.until-g.tick);
            if(e.skill==3)WorldRing(e.to,82,new Color(.4f,.9f,.72f,.61f),g.cave);
        }
        if(!classicFx)DrawImpacts(g);
        var original=GUI.matrix;
        if(!g.cave&&g.boss!=null&&g.tick>=g.strikeTick-30){
            WorldRing(g.strike,g.StrikeRadius,danger,g.cave,2.0f);
            WorldRing(g.strike,g.StrikeRadius*(g.strikeTick-g.tick)/30f,danger,g.cave,2.0f);
        }
        DrawQuest(g);
        if(g.Warning){
            WorldRing(g.slam,g.Radius,danger,g.cave,2.1f);
            if(g.Hollow)WorldRing(g.slam,60,Jade,g.cave,2.0f);
            WorldRing(g.slam,Mathf.Lerp(g.Hollow?60:0,g.Radius,(g.slamTick-g.tick)/30f),Hex("E2B967"),g.cave,1.5f);
        }
        if(g.elite!=null&&g.tick<g.impactUntil){
            float k=1-(g.impactUntil-g.tick)/9f;
            WorldRing(g.slam,g.Radius*(1+k*.22f),new Color(1,.44f,.18f,1-k),g.cave,2.0f);
            for(int i=0;i<12;i++){
                float angle=i*Mathf.PI/6;
                var ray=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                Line(WorldPoint(g.slam+ray*(k*g.Radius),g.cave),WorldPoint(g.slam+ray*((.65f+k*.55f)*g.Radius),g.cave),2.6f,new Color(1,.69f,.3f,1-k));
            }
        }
        foreach(var m in g.Active){
            if(m.entry>g.tick)continue;
            if(!battle.TryGround(m.pos,g.cave,battle.Landing(m.pos,g.cave),out var at))continue;
            float depth=battle.GroundScale(m.pos,g.cave);
            if(m.stun>g.tick)Gem(at+Vector2.up*(58*depth),8,Gold);
            if(m==g.elite)continue;
            if(m.general&&m.fire>0&&m.fire-g.tick<=22){
                Line(at-Mathf.Min(46,22*depth)*Vector2.up,WorldPoint(Defense.Home,g.cave),m.fire-g.tick<6?3.6f:1.15f,danger);
                WorldRing(Defense.Home,26,danger,g.cave,1.7f);
            }
            float size=m==g.boss?36:m.general?32:m.xp==5?21:14;
            float bottom=at.y-(size*1.25f+4f)*depth;
            if(m.slow>g.tick){
                float chill=Mathf.Clamp01((m.slow-g.tick)/10f);
                var frost=new Color(.42f,.91f,1,chill);
                Box(at.x-8*depth,at.y+2*depth,16*depth,2,frost);
                if(!classicFx)Gem(at+Vector2.up*3*depth,5*depth,frost);
            }
            if(m.hp<m.max||m.general){
                Box(at.x-13,bottom,26,3,Ink);
                Box(at.x-13,bottom,26*m.hp/m.max,3,m.broken>g.tick?Gold:danger);
            }
        }
        if(!g.cave){
            for(int i=0;i<35;i++){
                float time=g.tick/30f+i*7.83f;
                float x=760-Mathf.Repeat(time*9+i*51,580)+22*Mathf.Sin(time);
                float y=Mathf.Repeat(time*18+i*73,1100);
                var leaf=new Vector2(x,y);
                if(battle.TryGround(leaf,false,30,out var a)&&battle.TryGround(leaf+new Vector2(Mathf.Cos(time*3)*5,2),false,30,out var b))Line(a,b,1.7f,Gold);
            }
        }
        if(g.dash>48)WorldRing(g.hero,18+(60-g.dash)*2,.43f*Color.white+new Color(0,.57f,.45f,(g.dash-48)/16f),g.cave,1.3f);
        float nearTop=float.MaxValue;
        if(!g.cave&&g.field.Count>0){
            foreach(var m in g.field)if(m.entry<=g.tick&&battle.TryGround(m.pos,false,battle.Landing(m.pos,false),out var p)){nearTop=Mathf.Min(nearTop,p.y);}
        }
        if(!g.Paused&&!g.cave&&g.field.Count>0){
            if(nearTop< float.MaxValue && nearTop>465)Text(320,425,320,"南路来敌  ↓  向下迎击",17,Gold);
            if(nearTop<43)Text(320,61,320,"北侧有敌  ↑  回防阵眼",17,danger);
        }
        string place=g.elite!=null?"松隐洞 · 试炼":g.cave?Caves[0]+(g.mine>=0?" · "+Defense.GemNames[g.mine]:g.treasure?" · 盗灵妖":g.large?" · 紫蝠":" · 小妖"):"银杏山门";
        if(g.pick){DrawCards(g);return;}
        if(g.reward){DrawRelics(g);return;}
        if(!g.Done){Status(g,place);ResultMotion();}
        if(!g.Paused&&!g.cave&&g.boss!=null){
            Frame(248,13,412,46);
            Text(248,11,412,$"{(g.Enraged?"狂暴":"决战")}    /    幽冥妖王     {Mathf.CeilToInt(g.boss.hp)} / {g.boss.max}    ·    {g.Duration-g.Seconds} 秒",16,Gold);
            Box(264,47,380,5,Ink);Box(264,47,380*g.boss.hp/g.boss.max,5,g.Enraged?danger:Violet);
        }else if(!g.Paused&&!g.cave&&g.field.Exists(m=>m.general)){
            Frame(248,13,412,44);
            int front=0,back=0;
            foreach(var m in g.field)if(m.general){if(m.archer)back++;else front++;}
            Text(248,10,412,$"第 {g.commanders} 轮围攻   ·   铁甲将 {front}   ·   弓将 {back}",16,Gold);
            foreach(var m in g.field)if(m.general){
                int x=260+(m.archer?2:0)*98+(m.column>0?98:0);
                Box(x,45,94,5,Ink);Box(x,45,94*m.hp/m.max,5,m.archer?Violet:danger);
            }
        }
        if(g.elite!=null&&!g.Paused){
            Frame(248,13,412,52);
            string duel=g.hidden?"揭印    /    幽篁君":$"{Defense.Realms[g.realm+1]}试炼  ·  {(g.realm>=3?"碧甲妖将":"紫甲妖将")}";
            Text(248,15,412,$"{duel}    {Mathf.CeilToInt(g.elite.hp)} / {g.elite.max}    ·    {(g.deadline-g.tick)/30f:F1} 秒",16,Gold);
            Box(264,51,380,5,Ink);Box(264,51,380*g.elite.hp/g.elite.max,5,Violet);
        }
        int left=g.NextEvent-g.Seconds;
        bool urgent=left<=12||g.field.Count>0;
        if(!g.Done)Prompt(g,Notice(g,urgent),urgent);
        if(g.Done){
            PaperPage();
            WashBand(297,27,366,71,!g.won);
            Brush(300,32,360,36,g.won?"山 门 无 恙":g.reason,Gold);
            Text(127,100,706,$"{(g.campaign?"守山长局":"快速守阵")}   ·   {g.Seconds/60:00}:{g.Seconds%60:00}   ·   妖潮 {Math.Min(g.WaveCount,g.wave)}/{g.WaveCount}   ·   斩妖 {g.kills}   ·   阵眼 {g.hp}/12",18,Soot);
            InkPanel(154,146,652,274);
            for(int i=0;i<3;i++){
                Diamond(i+1,244+i*195,197,61,g.ranks[i]>0);
                Text(275+i*195,179,105,$"{Defense.Skills[i]} {g.ranks[i]}",18,Gold);
            }
            Box(191,238,578,1,Bronze);
            Text(165,243,630,$"回防 {g.returns} 次    漏怪 {g.leaks}    斩将 {g.GeneralsDown}    修补 {g.repairs} 次    余石 {g.Balance}",16,Ivory);
            Text(165,275,630,$"{Defense.Realms[g.realm]} {g.level}  ·  淬锋 {g.forge} 层  ·  流光剑 +{g.gear[0]}   玄鳞甲 +{g.gear[1]}   踏云靴 +{g.gear[2]}  ·  花费 {g.spent} 灵石",15,Jade);
            if(g.campaign){
                Text(165,307,630,$"{Defense.Arts[g.art]}    ·    {(g.vanquished?"幽篁君已伏诛":g.relic?"山河印已成":$"南路寻印 {g.seals}/3")}",16,Gold);
                Text(165,339,630,$"雷系 {g.Pieces(0)} 件   山系 {g.Pieces(1)} 件    ·    余晶 {g.crystals}    合成 {g.crafted} 次",15,Ivory);
            }
            Text(165,375,630,"Tab  查看功法词条",15,Gold);
            ActionRow(ResultsExit,"空格 / R   返回主菜单",Ivory,true);
        }
    }
    static readonly int[] RelicIcons={0,11,3};
    static readonly string[] GearEffects={"全招冷却缩短 8%","气血上限与当前气血 +25","闪避冷却 −0.33 秒，移速 +16"};
    string Notice(Defense g,bool urgent){
        int left=g.NextEvent-g.Seconds;
        bool assault=g.field.Count>0;
        if(g.Done)return "战局结束    ·    空格或 R 返回主菜单";
        if(!urgent&&g.shortageUntil>g.tick)return "灵石不足    ·    当前余额 "+g.Balance;
        if(g.cave&&assault&&g.elite==null)return "山门遇袭！按 T 回防";
        if(g.Warning){
            if(g.hidden)return g.Hollow?"退到外圈或进入青圈！":"立刻离开赤圈！";
            if(g.elite!=null)return "离开赤圈！    左 Shift 闪避";
            int at=g.strikeTick-g.tick;
            return g.boss!=null&&at<=30&&!g.cave?$"{Mathf.Max(0,at)} 刻后妖王落击 · 看赤圈！":g.Enraged?"狂暴    ·    赤圈扩大，注意闪避":"妖王降临    ·    留意脚下赤圈";
        }
        if(g.elite!=null)return "击败妖将夺取证明    ·    T 放弃并回宗";
        if(g.cave){
            if(g.hidden&&g.elite!=null)return "揭印 · 幽篁君    ·    T 撤离";
            if(g.elite!=null)return $"{(g.realm>=3?"碧甲":"紫甲")}妖将试炼 · {Mathf.Max(0,(g.deadline-g.tick)/30f):F1} 秒 · T 撤退";
            if(assault)return $"山门遇袭！{left} 秒后{g.NextName}    ·    T 回宗";
            if(g.relic&&!g.vanquished&&g.Seconds>=10&&g.Seconds%10<4)return "H  揭印挑战幽篁君 · 30 秒内击败";
            if(g.Ready&&g.Seconds>=10&&g.Seconds%10<4)return $"G  {Defense.Realms[g.realm+1]}突破试炼已就绪";
            if(g.tick<g.retryUntil)return "挑战超时   ·   进度保留，可再次挑战";
            if(g.mine>=0)return $"{Defense.GemNames[g.mine]} · 每只 {Defense.GemYield[g.mine]} 灵晶 · {g.crystals} 持有";
            if(g.treasure)return $"盗灵妖 已斩 {g.treasureKills}    ·    E 回修为档";
            if(g.tick<g.msgEnd)return g.message;
            if(g.Seconds>=10&&g.Seconds%10<4&&g.forge<Defense.ForgeMax)
                return g.stones<g.ForgeCost?$"淬锋还差 {g.ForgeCost-g.stones} 灵石    当前 {g.Balance}":$"B  淬锋   ·   {g.ForgeCost} 灵石";
            if(g.campaign&&g.clearTime>0&&left>22)return $"近 15 杀 {g.clearTime:F1} 秒    ·    {(g.large?(g.clearTime>10.5?"可降档":"保持大妖"):(g.level>=4&&g.clearTime<=10.5?"可试大妖":"继续修炼"))}";
            if(g.campaign&&g.Seconds>=10&&g.Seconds%12>=8)return "I 炼器阁 · 7/8/9 灵晶修炼 · T 回宗";
            return g.large?"紫蝠修为五倍 · Q 换档 · E 盗灵妖 · T 回宗":"小妖修炼 · Q 换档 · E 盗灵妖 · G 突破试炼";
        }
        if(g.hidden)return "幽篁君    ·    T 撤退并回宗";
        if(g.boss!=null)return g.Enraged?"妖王狂暴 · 躲开赤圈":"妖王降临 · 留意脚下赤圈";
        if(g.field.Exists(m=>m.general))return $"四将围攻    ·   已斩 {g.GeneralsDown}/8    ·   弓将在南侧";
        if(assault)return $"第 {g.wave} 波    ·    余妖 {g.field.Count}";
        if(g.Seeking)return $"南路寻印    {g.seals}/3    ·    {(g.sealEnd-g.tick)/30f:F1} 秒";
        if(g.tick<g.msgEnd)return g.message;
        if(g.CanFuse)return g.stones<280?$"山河印材料齐备 · 合成还差 {280-g.stones} 灵石":"J 合山河印    ·    四将材料齐备";
        if(g.hp<12)return g.stones<120?$"V 修补阵眼还差 {120-g.stones} 灵石":"V 修补阵眼    ·    120 灵石换 3 点";
        return $"{left} 秒后{g.NextName} · "+(g.campaign?"T 入洞 · H 寻印":"T 入洞修炼 · F1 操作");
    }
    void DrawRelics(Defense g){
        PaperPage();
        Text(0,79,960,$"破境    /    {Defense.Realms[g.realm]}",30,Soot);
        Text(0,124,960,"已消耗妖将证明    ·    气血上限 +10    ·    战局暂停",16,Pine);
        for(int s=0;s<3;s++){
            int x=63+284*s;
            InkPanel(x,188,266,190);
            if(new Rect(x,188,266,190).Contains(Pointer))Box(x,188,266,4,Jade);
            GearIcon(RelicIcons[s],x+101,201,64);
            if(g.gear[s]>=3){
                Text(x,273,266,Defense.GearNames[s]+" · 已满阶",19,Gold);
                Text(x,316,266,"请选择其他装备",15,Jade);
                continue;
            }
            Text(x,273,266,$"{s+1}   {Defense.GearNames[s]}   +{g.gear[s]} → +{g.gear[s]+1}",19,Gold);
            Text(x,316,266,GearEffects[s],15,Color.white);
        }
        RewardMotion(g);
        WashBand(165,405,630,43);
        Text(0,407,960,"按 1、2、3 任选一件    ·    每件最多强化三次    ·    本局生效",16,Jade);
    }
}
