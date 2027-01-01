using UnityEngine;

// 菜单状态与逻辑时钟回归：不改战斗属性、计时步长或裁定。
public sealed partial class Game {
    void CheckMenus(){
        bool wasVerifying=verifying;verifying=true;
        try{
            // Build the same F2 test view, then leave it by camera restore (the View exit).
            ResetGame(false,true);SelectMenu(0);
            PlaceCamera();
            var start=battle.Surface(run.hero,false);
            var reference=battle.Surface(new Vector2(480,350),false);
            Expect(!GetComponent<Camera>().orthographic && Mathf.Abs(reference.y-314.65f)<.5f,"34 reference "+reference);
            inspect=true;View(21,32);
            bool posed=inspect&&Quaternion.Angle(transform.rotation,Quaternion.Euler(32,21,0))<.05f;
            inspect=false;View(0,34);
            var mark=battle.Surface(run.hero,false);
            Expect(posed&&Mathf.Abs(transform.eulerAngles.x-34)<.05f && Mathf.Abs(mark.x-480)<.25f && Vector2.Distance(mark,start)<.1f,"F2 restore "+mark);
            ResetGame(false,false);MenuPage(Page.Title);
            void Expect(bool state,string what){if(!state)throw new System.Exception("Menu "+what);}
            Expect(page==Page.Title&&!playing&&selected==0,"title select");
            Expect(skills&&gearIcons,"icon sheets");
            MenuPage(Page.Quit);SelectMenu(1);
            Expect(!playing&&!paused&&page==Page.Title,"cancel exit on title");
            SelectMenu(0);
            Expect(playing, "playing after start");
            Expect(run.campaign, "campaign mode");
            Expect(run.Duration == 960, "campaign duration");
            run.Travel();
            Expect(run.cave, "travel to farm");
            int t0 = run.tick;
            AdvanceBattle(Vector2.zero, 1f / 30f);
            Expect(run.tick > t0, "clock advances while unpaused");
            LoseFocus();
            Expect(page == Page.Pause, "focus loss opens pause page");
            Expect(paused, "focus loss pauses run");
            int tFrozen = run.tick;
            var heroFrozen = run.hero;
            for (int i = 0; i < 60; i++) { AdvanceBattle(new Vector2(1f, 0f), 1f / 30f); }
            Expect(run.tick == tFrozen, "tick frozen while paused");
            Expect(run.hero == heroFrozen, "hero frozen while paused");
            foreach(var modal in new[]{Page.Restart,Page.Return,Page.Quit}){
                MenuPage(modal);
                SelectMenu(1);
                Expect(paused&&page==Page.Pause,"cancel "+modal);
            }
            SelectMenu(0);
            Expect(!paused, "select 0 resumes");
            int guard = 0;
            while (!run.pick && guard < 1800) { AdvanceBattle(Vector2.zero, 1f / 30f); guard++; }
            Expect(run.pick, "pick reached within bound");
            LoseFocus();
            Expect(page == Page.Pause, "second focus loss pause page");
            Expect(paused, "second focus loss paused");
            int tPick = run.tick;
            SelectMenu(0);
            Expect(!paused, "resume after second focus loss");
            AdvanceBattle(Vector2.zero, 1f / 30f);
            Expect(run.pick, "pick remains after resume");
            Expect(run.tick == tPick, "pick freezes time after resume");
            Expect(paper&&paintings&&medallions[3],"ink UI");
            Expect(!CardInput(new Vector2(Card(0).xMax+5,200))&&run.pick,"card gutter");
            CardInput(LockButton(1).center);
            Expect(run.pick&&run.locked==1,"lock without choice");
            int first=run.offers[1][0],balance=run.stones;
            CardInput(Reroll.center);
            Expect(run.locked==1&&run.stones==balance-Defense.WashCost&&run.offers[1][0]==first,"locked wash");
            CardInput(LockButton(1).center);
            Expect(run.locked==-1,"unlock");
            CardInput(Card(0).center);
            Expect(!run.pick, "choose clears pick");
            AdvanceBattle(Vector2.zero,1f/30f);
            Expect(run.tick>tPick,"time resumes after choice");
            ResetGame(false, false);
            Expect(page == Page.Title, "reset returns title");
            SelectMenu(1);
            Expect(run.Duration == 300, "quick mode duration");
            Expect(!run.campaign, "quick mode not campaign");
            ResetGame(false,false);help=true;LoseFocus();
            Expect(!help&&!playing&&page==Page.Title,"title blur");
            ResetGame(true,true);
            WorkshopClick(SlotRow(4).center);
            WorkshopClick(FamilyRow(1).center);
            WorkshopClick(GradeArrow(1).center);
            Expect(slot==4&&family==1&&grade==1,"equipment selection");
            run.crystals=Defense.Price(grade);
            WorkshopClick(WorkshopAction(3).center);
            Expect(run.stock[1,4,1]==1&&run.crystals==0,"shop purchase once");
            WorkshopClick(WorkshopAction(0).center);
            Expect(run.worn[4]==1,"wear selected item");
            WorkshopClick(WorkshopAction(3).center);
            Expect(run.stock[1,4,1]==1&&run.crystals==0,"reject unaffordable purchase");
            Debug.Log("UI menu regression PASS");
        }finally{verifying=wasVerifying;Time.timeScale=1;ResetGame(false,false);}
    }
}
