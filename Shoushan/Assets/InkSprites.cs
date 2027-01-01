using UnityEngine;

// 像素帧共用脚下锚点。0 站立，1、2 迈步或扑跃，3 施法。
public static class InkSprites {
    // Five hand-drawn views from east through south and north. West uses mirrored frames.
    static string[] Turn(int view,int pose){
        bool rear=view>=3, diagonal=view==1||view==3;
        string[] head=diagonal?new[]{
            "         ###","        #bbb#","       #cttt#","     ###bbbbb##",
            "   ##bbbbbbbbbb#","  #bb#bbbbbbbbbb#"," #bb# #bbb#bb#bb#",
            " #b#  #bbbs#ss#s#"," #b#  #bbpss#ss##","  #b# #bbpsssss#",
            "   #bb#b#dtppp#"
        }:new[]{
            "          ###","         #bbb#","        #ctttt#","       ##bbbbb##",
            "      #bbbbbbbbb#","     #bbbbbbbbbbb#","     #bbb#bbb#bbb#",
            "     #bbss#b#ssbb#","     #bps#sss#spb#","     #bbpssssspb#",
            "      #b#dpppd#b#"
        };
        if(rear){
            head[6]=diagonal?" #bb# #bbbbbbbss#":"     #bbbbbbbbbbb#";
            head[7]=diagonal?" #b#  #bbbbbbbs#":"     #bbbbbbbbbbb#";
            head[8]=diagonal?" #b#  #bbbbbbbp#":"      #bbbbbbbbb#";
            head[9]=diagonal?"  #b# #bbbbbbb#":"      #bbbbbbbbb#";
            head[10]=diagonal?"   #bb#b#bbbd#":"       #bbbbbbb#";
        }
        string[] coat=diagonal?new[]{
            "    ###dwwdttw#","     #wwwdwwtw#","    #dww#dwwtwd#","    #dww#dttttg#",
            "    #dwd#tgggtd#","    #tts#wwdww#","   #ct##wwdwwwd#","  #ct##dwwdwwwd#",
            " #ct##dwwdwwwdwd#","  ##ddwwddwwddddd#"
        }:new[]{
            "      #wwdtttdww#","     #ww#wdtdw#ww#","    #dww#wwtdw#wwd#","    #dwd#ttttt#dwd#",
            "    #dwd#tgggt#dwd#","    #tts#wwdww#stt#","     ###dwwdwwd###","      #dwwdwwwwd#",
            "     #dwwwdwwdwwd#","    #ddddwwddwdddd#"
        };
        if(rear){
            coat[0]=diagonal?"    ###dwwwwww#":"      #wwbbbwwww#";
            coat[1]=diagonal?"     #wwwdwwww#":"     #ww#bbbdw#ww#";
            coat[2]=diagonal?"    #dww#wwwwwd#":"    #dww#bbwww#wwd#";
            coat[4]=diagonal?"    #dwd#tttttd#":"    #dwd#ctttt#dwd#";
            if(!diagonal){coat[5]="    #tts#wtcww#stt#";coat[6]="     ###wtwwwwd###";coat[7]="      #dtwwwwwdd#";}
        }
        string[] feet=pose==1?new[]{"      #bbb# #bb#","      #bb#","      ###"}:
            pose==2?new[]{"       #bb# #bbb#","             #bb#","              ###"}:
            new[]{"      #bbb# #bbb#","      #bb#   #bb#","      ###    ####"};
        if(pose==1)coat[9]="     #ddwwwddwddd#";
        if(pose==2)coat[9]="     #dddwwddwwwdd#";
        var rows=new string[24];
        head.CopyTo(rows,0);coat.CopyTo(rows,11);feet.CopyTo(rows,21);
        var grid=new char[24][];
        for(int i=0;i<24;i++)grid[i]=rows[i].PadRight(23).ToCharArray();
        void Dot(int x,int y,char c){if(x>=0&&x<23&&y>=0&&y<24)grid[y][x]=c;}
        int grip=diagonal?14:16, hand=pose==3?(rear?11:16):15;
        if(pose==3)for(int i=12;i<=15;i++){Dot(grip,i,'t');Dot(grip+1,i,'w');}
        int length=pose==3?7:5;
        for(int i=1;i<=length;i++){
            int x=grip+(diagonal?i:i/2),y=hand+(rear?-i:i);
            Dot(x-1,y,'t');Dot(x,y,'c');Dot(x+1,y,'#');
        }
        Dot(grip,hand,'s');Dot(grip+1,hand,'g');Dot(grip-1,hand,'g');
        for(int i=0;i<24;i++)rows[i]=new string(grid[i]);
        return rows;
    }
    public static Texture2D Make(bool hero,int pose,int view=0){
        var art=hero?new[]{
            "          ###          ",
            "         #bb##         ",
            "        #cttt#         ",
            "     ####bbbbb##       ",
            "   ##bb#bdbbbbbb#      ",
            "  #bb##bbbbb#bbb#      ",
            " #b## #bb#b#ssss#      ",
            " #b#  #bb#sssp#s#      ",
            " ##   #bbppsssss#      ",
            "  ### #b#dtsssp#       ",
            "   #b##b#wwttd#     ## ",
            "    #bb#wwwdww##  ##c# ",
            "     ##dwwwwdwww##cc#  ",
            "     #dwwdw#dwdsstc#   ",
            "    #dwwwd#ttt##gc#    ",
            "    #dwwd#bggt##g##    ",
            "    #ddd#wwwwdd#       ",
            "  ##ttt#wwdwwdwd#      ",
            " #tt# #wwdwwwdwwd#     ",
            "#tc# #wwdwwwddwwd#     ",
            "#c# #dddwwddbbddd#     ",
            "    #bbbb##  #bb#      ",
            "    #bb#     #bbb#     ",
            "     ##       ###      "
        }:new[]{
            "   v          v    ",
            "  vp    v    pv    ",
            "  #pv  ppv  vp#    ",
            "  #bp##vvv##pb#    ",
            "  #b#ppvvvpp#b#    ",
            "  #bpbbpppbbpb#    ",
            " #ppbb#bbb#bbpp#   ",
            " #bbrrr#b#rrrbb#   ",
            "  #bbbwbbbwbbb#    ",
            " #ppbb#ddd#bbpp#   ",
            " #bb#b#w#w#b#bb#   ",
            " #pb##bbbbb##bp#   ",
            " #bb# #vvv# #bb#   ",
            " #dd#  ###  #dd#   "
        };
        if(hero&&view!=0)art=Turn(view,pose);
        else if(hero&&pose!=0){
            string[] hem=pose==1?new[]{
                " ##tt##dwwdwwdd#"," #ct##wwwdwwwdwd#","  ## #dddwwddddd#",
                "      #bbb##bb#","        #bb#bb#","         #bbbb#"
            }:pose==2?new[]{
                " #tt##dwwwwwdwd#"," #c##wwwdwwwwddd#","  ##dddwwddbbdd#",
                "  #bb###  #bbb#"," #bb#       #bb#","  ##         ####"
            }:new[]{
                " #tt###wwwdwwwwwd#","#cc##wwwddwwwdwwdd#","#c##ddwwwdddbbddd#",
                "  ###bbb##   #bb#","    #bb#     #bbb#","    ###       ###"
            };
            System.Array.Copy(hem,0,art,18,6);
            if(pose==2){
                art[7]=" #b## #bb#sssp#s#";art[16]="  #ttddd#wwwwdd#";
                art[17]=" #ttt##wwdwwdwd#";
            }
            if(pose==3){
                art[10]="   #b##b#wwttd#      #c";
                art[11]="    #bb#wwwdww#####gc##";
                art[12]="     ##dwwwwdwwwwsst#  ";
                art[13]="     #dwwdw#ddddd###   ";
                art[14]="    #dwwwd#ttt##       ";
                art[15]="    #dwwd#bggt##       ";
            }
        }else if(!hero&&pose!=0){
            art[0]=pose==1?"  v       v    v":"     v     v   ";
            art[1]=pose==1?"  pv     vv   pv":"   v  p  vv   v";
            art[11]=pose==1?"#pb# #bbbbb##bp#":" #bp##bbbbb# #bp#";
            art[12]=pose==1?"#bd#  #vvv# #bb#":" #bb# #vvv#  #db#";
            art[13]=pose==1?" ##    ###   #dd#":"#dd#   ###    ##";
        }
        var palette=hero?"#1b192a b27283c d9db7cb weff9ff t16888a c71ffdd sffdaae pc87553 gffbc42":
            "#190f29 b35204e p622b86 vb56bf7 rff3355 wffcea6 d9373bd";
        int width=0;
        foreach(var row in art)width=Mathf.Max(width,row.Length);
        var image=new Texture2D(width,art.Length,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
        var pixels=new Color32[width*art.Length];
        foreach(var swatch in palette.Split(' ')){
            ColorUtility.TryParseHtmlString("#"+swatch.Substring(1),out var color);
            for(int y=0;y<art.Length;y++)
                for(int x=0;x<art[y].Length;x++)
                    if(art[y][x]==swatch[0])pixels[(art.Length-1-y)*width+x]=color;
        }
        image.SetPixels32(pixels);image.Apply(false,false);
        return image;
    }
}
