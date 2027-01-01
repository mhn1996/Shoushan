using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// 坐标与战斗平面对齐。y 为地面纵深，h 为高度，45 度正交投影下均以像素计。
public sealed class CourtBuilder {
    readonly List<Vector3> v=new List<Vector3>();
    readonly List<Color32> colors=new List<Color32>();
    readonly List<int> indices=new List<int>();
    readonly System.Random random=new System.Random(2718);
    GameObject root;
    Material mat;
    float Rand(float a,float b)=>a+(b-a)*(float)random.NextDouble();
    static Vector3 P(float x,float y,float h)=>new Vector3(x-480,h*1.414214f,(270-y)*1.414214f)/32;
    static Color C(int hex,float shade=1)=>new Color((hex>>16&255)*shade/255,(hex>>8&255)*shade/255,(hex&255)*shade/255,hex>0xffffff?.4f:1);
    // Alpha is a material ID on opaque meshes. 102 = emissive, 255 = ordinary.
    enum Surface : byte { Stone=180, Cap=190, Tile=200, Cloud=210, Water=220, Paving=230 }
    static Color Tagged(Color c,Surface id){c.a=(byte)id/255f;return c;}
    void Q(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color tint){
        int i=v.Count;
        v.Add(a);v.Add(b);v.Add(c);v.Add(d);
        for(int j=0;j<4;j++)colors.Add(tint);
        indices.Add(i);indices.Add(i+1);indices.Add(i+2);
        indices.Add(i);indices.Add(i+2);indices.Add(i+3);
    }
    void Group(string name){
        string path="Assets/Court/"+name+".asset";
        var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!m){m=new Mesh();AssetDatabase.CreateAsset(m,path);}
        m.Clear();m.indexFormat=IndexFormat.UInt32;
        m.SetVertices(v);m.SetColors(colors);m.SetTriangles(indices,0);m.RecalculateNormals();
        EditorUtility.SetDirty(m);
        var obj=new GameObject(name);
        obj.transform.SetParent(root.transform,false);
        obj.AddComponent<MeshFilter>().sharedMesh=m;
        obj.AddComponent<MeshRenderer>().sharedMaterial=mat;
        v.Clear();colors.Clear();indices.Clear();
    }
    void Box(float x,float y,float h,float w,float d,float height,int hex,float shade=1,Surface? surface=null){
        var a=P(x-w/2,y-d/2,h);var b=P(x+w/2,y-d/2,h);
        var c=P(x+w/2,y+d/2,h);var e=P(x-w/2,y+d/2,h);
        var up=P(0,0,height)-P(0,0,0);
        var tint=C(hex,shade);
        Q(a+up,b+up,c+up,e+up,surface.HasValue?Tagged(tint,surface.Value):tint);
        if(height<=0)return;
        Q(e,c,c+up,e+up,C(hex,shade*.74f));Q(b,a,a+up,b+up,C(hex,shade*.62f));
        Q(a,e,e+up,a+up,C(hex,shade*.5f));Q(c,b,b+up,c+up,C(hex,shade*.87f));
        Q(a,b,c,e,C(hex,shade*.4f));
    }
    void Beam(Vector3 a,Vector3 b,float width,int color){
        var dir=(b-a).normalized;
        var side=Vector3.Cross(dir,Abs(dir.y)>.94f?Vector3.forward:Vector3.up).normalized*width/64;
        var top=Vector3.Cross(side,dir);
        var offset=side+top;
        for(int i=0;i<4;i++){
            var next=Vector3.Cross(offset,dir);
            Q(a+offset,b+offset,b+next,a+next,C(color,.72f+.25f*(offset+next).normalized.y));
            offset=next;
        }
    }
    void Lantern(float x,float y,float h){
        Box(x,y,h,15,10,3,0x988875);
        Box(x,y,h+3,10,7,8,0x625569);
        Box(x,y,h+11,15,10,2,0xc7a078);
        Box(x,y,h+13,9,7,11,0x1ffb43c);
        Box(x,y+3.6f,h+14,5,1,9,0x1ffef96);
        Box(x,y,h+24,16,11,2,0x553546);
        Box(x,y,h+26,11,7,3,0xa97c54);
        Box(x,y,h+29,4,3,3,0x1ffca68);
    }
    void Rail(float x,float y,float end,float depth,int count){
        var line=new Vector2[count+1];
        for(int i=0;i<=count;i++){
            line[i]=new Vector2(Lerp(x,end,(float)i/count),Lerp(y,depth,(float)i/count));
            if(i>0){
                for(int step=0;step<4;step++){
                    Vector2 a=Vector2.Lerp(line[i-1],line[i],step/4f),b=Vector2.Lerp(line[i-1],line[i],(step+1)/4f);
                    Box(a.x,a.y,0,5,4,1,0x5e5a59,.82f);
                    Box(a.x,a.y+3,0,3,2,1,0x4a4e45,.8f);
                }
            }
        }
        for(int i=0;i<=count;i++){
            Vector2 pos=line[i];
            if(i>0){
                // Both endpoints are positions on the rail, never segment deltas.
                Vector2 prev=line[i-1];
                foreach(int h in new[]{4,13}){
                    var a=P(prev.x,prev.y,h);
                    var b=P(pos.x,pos.y,h);
                    if((a-b).sqrMagnitude>36)throw new System.InvalidOperationException("Rail span exceeds 6 world units");
                    Beam(a,b,h==4?8:5,0x9997a3);
                }
            }
            Box(pos.x,pos.y,0,12,8,2,0x696c76,.9f);
            Box(pos.x,pos.y,2,10,7,16,0x888599);
            Box(pos.x,pos.y,18,12,9,2,0xb9b2af);
            Box(pos.x,pos.y,20,7,5,4,0x928fa0);
            for(int p=0;p<4;p++){
                float d=(p<2?-1:1)*(p%2==0?6:2);
                Box(pos.x+d,pos.y+2,4,3,4,2,0x555e58,.88f);
            }
        }
    }
    void Roof(float x,float y,float h,float w,float d){
        for(int side=-1;side<=1;side+=2){
            Vector3 Tile(float u,float f){
                float lift=Pow(Abs(u),6)*f*f*16+Pow(Abs(u),16)*7;
                return P(x+w*u*(.79f+.21f*f),y+side*d*f,h+26*(1-f)*(1-f)+lift);
            }
            int n=RoundToInt(w/3);
            for(int i=0;i<n;i++){
                float u=2f*i/n-1,b=2f*(i+1)/n-1;
                for(int j=0;j<6;j++){
                    float a=j/6f,f=(j+1)/6f;
                    Q(Tile(u,a),Tile(b,a),Tile(b,f),Tile(u,f),Tagged(C(0x374559,Rand(.78f,1.12f)),Surface.Tile));
                    Beam(Tile(u,a),Tile(u,f),1.9f,0x80929a);
                }
                if(side>0){
                    var lip=Tile(u,1);
                    Box(lip.x*32+480,270-lip.z*22.6274f,lip.y*22.6274f-4,3,3,4,0x416171);
                    if(i%3==0)Box(lip.x*32+480,274-lip.z*22.6274f,lip.y*22.6274f-4,2,1,2,0xeeb664);
                }
                Beam(Tile(u,1),Tile(b,1),4,0xb6814b);
                Beam(Tile(u,0),Tile(b,0),5,0x998875);
            }
        }
        Box(x,y,h-10,1.8f*w,1.65f*d,9,0x622f2b);
        Box(x,y,h-5,1.82f*w,1.7f*d,2,0xd49652);
    }
    void Hall(float x,float y,float baseH,float w){
        foreach(int side in new[]{-1,1}){
            float px=x+side*(w-31);
            for(int i=-1;i<=1;i+=2){
                Box(px,y+18*i,baseH,12,9,58,0xaf4330);
                Box(px,y+18*i,baseH,19,13,6,0xa69891);
                Box(px,y+18*i,baseH+45,18,12,6,0xc2844c);
            }
            // Stacked brackets and bronze bands at the eaves.
            for(int level=0;level<3;level++){
                Box(px,y+24+level*3,baseH+36+level*5,16+level*8,10,4,level==1?0x31545a:0xb26538);
                Box(px,y+24,baseH+6+level*3,13,2,1,0xe8af61);
            }
            Box(px,y,baseH+49,23,53,6,0x702b29);
            float window=x+side*(w-54);
            Box(window,y+8,baseH,30,5,48,0x512f34);
            Box(window,y+11,baseH+13,25,1,27,0x1ec8e36);
            for(int bar=-2;bar<=2;bar++)
                Box(window+bar*5,y+12,baseH+12,1.6f,1,29,0x612d21);
            for(int bar=0;bar<=4;bar++)
                Box(window,y+13,baseH+12+bar*7,28,1,1.4f,0x572a21);
            Lantern(px+side*17,y+25,baseH);
            Box(px-side*11,y+22,baseH+28,10,7,15,0x1ff8829);
            Box(px-side*11,y+22,baseH+42,13,9,3,0x442435);
            Box(px-side*11,y+22,baseH+26,12,9,2,0x9f562b);
            Box(px-side*11,y+22,baseH+20,2,2,6,0xe54927);
        }
        Box(x,y+18,baseH+43,w*1.6f,8,8,0x8e3726);
        for(int j=-8;j<=8;j++){
            float px=x+j*w*.092f;
            Box(px,y+29,baseH+49,6,12,5,0x622f2d);
            Box(px,y+35,baseH+50,4,3,3,0xe1b061);
        }
        Box(x,y+24,baseH+41,46,3,15,0xdba55f);
        Box(x,y+26,baseH+43,42,2,11,0x18334a);
        Roof(x,y,baseH+60,w,36);
    }
    readonly Dictionary<string,Material> trees=new Dictionary<string,Material>();
    void Tree(float x,float y,bool gold,float scale){
        string key=gold?"Ginkgo":"Pine";
        if(!trees.TryGetValue(key,out Material material)){
            string path="Assets/Court/"+key+".mat";
            material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!material){
                material=new Material(Shader.Find("Shoushan/Foliage"));
                AssetDatabase.CreateAsset(material,path);
            }
            material.mainTexture=AssetDatabase.LoadAssetAtPath<Texture>("Assets/Court/"+key+".png");
            EditorUtility.SetDirty(material);
            trees.Add(key,material);
        }
        bool inside=root.transform.Find("Seal")!=null;
        float size=(gold?182:215)*scale;
        var tree=GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.DestroyImmediate(tree.GetComponent<Collider>());
        tree.name=gold?"银杏":"苍松";
        tree.transform.SetParent(root.transform,false);
        tree.transform.rotation=Quaternion.Euler(39,0,0);
        tree.transform.localScale=new Vector3((x%7<3?-1:1)*size/32,size*.88f/32,1);
        tree.transform.position=P(x,y,0)+tree.transform.up*((gold?.43f:.36f)*size*.88f/32)+(inside?Vector3.right*60:Vector3.zero);
        tree.GetComponent<Renderer>().sharedMaterial=material;
    }
    void Ring(float radius,float h,float height,int color){
        Vector3 At(int i,float z)=>P(480+Cos((i+.5f)*PI/4)*radius,245+Sin((i+.5f)*PI/4)*radius*.707f,z);
        for(int i=0;i<8;i++){
            Q(At(i,h),At(i+1,h),At(i+1,h+height),At(i,h+height),C(color,.64f));
            Q(At(i,h+height),At(i+1,h+height),P(480,245,h+height),P(480,245,h+height),C(color));
        }
    }
    void Altar(){
        Ring(99,0,5,0x625966); Ring(95,5,3,0xd09645); Ring(91,8,1,0x534959);
        Ring(80,9,1,0x1ffb739);Ring(77,10,1,0x8b5841);
        Ring(46,11,1,0x1ffcf61);Ring(43,12,1,0x436263);
        for(int i=0;i<8;i++){
            float a=i*PI/4;
            Vector3 Mark(float r,float offset)=>P(480+r*Cos(a)-offset*Sin(a),245+.707f*(r*Sin(a)+offset*Cos(a)),12);
            for(int j=0;j<3;j++){
                int r=49+7*j;
                if((i&(1<<j))==0)Beam(Mark(r,-12),Mark(r,12),3,0x1ffdc66);
                else foreach(int side in new[]{-1,1})Beam(Mark(r,side*3),Mark(r,side*12),3,0x1ffdc66);
            }
            float b=a+PI/8;
            Box(480+Cos(b)*90,245+Sin(b)*64,8,11,8,6,0xb6773c);
            Box(480+Cos(b)*90,245+Sin(b)*64,14,8,6,4,0x1ffe081);
            var left=P(480+Cos(a)*17,245+Sin(a)*12,33);
            var right=P(480+Cos(a+PI/4)*17,245+Sin(a+PI/4)*12,33);
            foreach(int h in new[]{14,59})Q(left,right,P(480,245,h),P(480,245,h),C(i%2==0?0x165fbdc:0x120bda1));
        }
    }
    // 分层岩块，压低靠近可走区域的一侧，避免遮住角色脚下。
    void Rock(float x,float y,float radius,float height,int color){
        const int sides=7;
        float angle=Rand(0,1),lean=Rand(-.27f,.27f)*radius;
        Vector3[] last=null;
        for(int layer=0;layer<4;layer++){
            var row=new Vector3[sides];
            float fraction=layer==0?0:layer==1?.46f:layer==2?.91f:1;
            for(int j=0;j<sides;j++){
                float a=angle+j*PI*2/sides;
                float r=radius*Rand(.76f,1.16f)*(layer==3?.54f:1-.23f*fraction);
                row[j]=P(x+r*Cos(a)+lean*fraction,y+r*.62f*Sin(a),height*fraction*(1+.09f*Cos(a))-3);
            }
            for(int j=0;j<sides;j++){
                int k=(j+1)%sides;
                float lit=.72f+.24f*Cos(angle+j*PI*2/sides);
                if(layer>0)Q(last[j],last[k],row[k],row[j],Tagged(C(color,lit*(.55f+.23f*layer)),Surface.Stone));
                if(layer==3)Q(row[j],row[k],P(x+lean,y,height),P(x+lean,y,height),Tagged(C(0x50716b,Rand(.68f,1.07f)),Surface.Cap));
            }
            last=row;
        }
    }
    void Retreat(){
        Box(480,267,-45,1350,850,41,0x18394c);
        // 石坪与十二方位的玉嵌线
        for(int j=0;j<24;j++)for(int i=0;i<23;i++){
            float x=18+42*i+21*(j%2),y=90+16*j;
            Box(x,y,-4,42,16,4,0x405964,Rand(.87f,1.08f),Surface.Paving);
        }
        Vector3 SealPoint(float angle,float r,float h)=>P(480+r*Cos(angle),268+r*.7071f*Sin(angle),h);
        for(int i=0;i<96;i++){
            float a=i*PI/48,b=(i+1)*PI/48;
            Q(SealPoint(a,181,1),SealPoint(b,181,1),SealPoint(b,208,1),SealPoint(a,208,1),C(0x1c3946));
            foreach(int r in new[]{48,54,175,182,208,213})
                Beam(SealPoint(a,r,2),SealPoint(b,r,2),r==182||r==208?1.8f:1,0x78ccb4);
            if(i%8==0){
                for(int j=-2;j<=2;j++)Beam(SealPoint(a+j*.026f,190,2),SealPoint(a+j*.026f,j==0?204:200,2),2,0xffcf6c);
                var tip=SealPoint(a,155,2);
                Q(tip,SealPoint(a-.07f,129,2),SealPoint(a,96,2),SealPoint(a+.07f,129,2),C(0x649793));
            }
        }
        for(int i=0;i<86;i++)Rock(Rand(-150,1100),Rand(-85,77),Rand(28,66),Rand(54,194),0x3e5968);
        foreach(int side in new[]{-1,1}){
            float X(float d)=>480+d*side;
            for(int i=0;i<40;i++){
                float y=Rand(120,565);
                Rock(X(Rand(488,564)),y,Rand(15,52),Rand(25,93),0x416170);
                Rock(X(Rand(75,490)),Rand(505,589),Rand(22,55),Rand(20,53),0x374858);
            }
            for(int i=0;i<3;i++){
                float x=X(192+i*12);
                Q(P(x,79,0),P(x+14,79,0),P(x+14,65,135),P(x,65,135),Tagged(C(0x8fdddd),Surface.Water));
            }
            Tree(X(327),99,false,1.2f);
            Tree(X(432),545,false,.96f);
            Rail(X(60),105,X(407),105,7);
            Rail(X(97),476,X(428),476,7);
            foreach(int d in new[]{112,368}){
                Lantern(X(d),111,0);Lantern(X(d),477,0);
            }
            for(int i=0;i<360;i++){
                float y=Rand(118,454);
                float x=X(Rand(295,453));
                Box(x,y,.15f,Rand(1,4),2,.4f,0xb8b577,Rand(.58f,1));
            }
        }
        for(int i=0;i<8;i++)Box(480,101-i*6,0,112,6,i*3+3,0x61737a);
        Hall(480,40,23,96);
        Group("Retreat");
        root.transform.Find("Retreat").localPosition=Vector3.right*60;
    }
    void Construct(){
        // Distant ranges behind the causeways.
        for(int k=0;k<3;k++)for(int i=0;i<46;i++){
            float x=Rand(-400,1360),y=-550+k*180+Rand(-67,67);
            float top=y-Rand(-76,65)-52*Sin(.016f*x+k*2)-k*19;
            float size=Rand(35,119);
            const int slices=17;
            Vector3[] last=null;
            for(int level=0;level<12;level++){
                var row=new Vector3[slices];
                for(int j=0;j<slices;j++){
                    float a=j*PI*2/slices;
                    float r=(.06f+.29f*Sqrt(level))*size*Rand(.76f,1.1f);
                    row[j]=P(x+r*Cos(a)-level*4,y+.58f*r*Sin(a),top-5*level*level+Rand(-8,7));
                }
                for(int j=0;j<slices;j++){
                    int b=(j+1)%slices;
                    float sun=.84f+.24f*Cos(j*PI*2/slices);
                    var tint=C(new[]{0x8baabd,0x4b7487,0x294967}[k],sun*Rand(.86f,1.12f));
                    if(level==0)Q(row[j],row[b],P(x,y,top+4),P(x,y,top+4),tint);
                    else Q(last[j],last[b],row[b],row[j],tint);
                }
                last=row;
            }
        }
        Group("Peaks");
        Box(480,677,-90,1100,1086,89,0x393949,1,Surface.Cloud);
        Box(480,90,-90,184,150,89,0x606475);
        for(int j=0;j<67;j++)for(int i=-1;i<29;i++){
            float x=i*40+j%2*20-70,y=144+16*j;
            float f=Abs(x-480);
            bool path=f<68||y<312&&f<180;
            bool outside=x<Ridge.Edge(y,false)||x>Ridge.Edge(y,true);
            if(y>316 && x>Ridge.Edge(y,true)+32)continue;
            Box(x,y,-1,40,16,1,outside?0x354849:path?0x7e8191:0x5b6571,Rand(.91f,1.05f),Surface.Paving);
        }
        for(int i=0;i<7;i++)Box(480,184-i*6,0,181,6,2+i*2,0x9291a0);
        for(int j=0;j<9;j++)Box(480,144-j*15,0,184,14.5f,15,0x807f88);
        Group("Courtyard");
        Hall(480,132,15,111);
        foreach(int side in new[]{-1,1}){
            float X(float d)=>480+side*d;
            Box(X(147),138,0,124,12,39,0xb6a79a);
            for(int block=0;block<6;block++){
                Box(X(96+block*20),145,0,19.5f,4,9,0x716577);
                Box(X(96+block*20),145,9,20,4,2,0xaaa095);
            }
            foreach(int post in new[]{102,184,203})Box(X(post),146,0,6,4,40,0x783836);
            Roof(X(147),138,44,77,17);
            Rail(X(201),144,X(314),186,4);
            Rail(X(314),186,X(465),143,4);
            Lantern(X(314),190,0);Lantern(X(106),195,0);
            Hall(X(373),291,0,86);
            for(int i=0;i<24;i++){
                float y=212+i*36;
                bool east=side==1;
                float x=Ridge.Edge(y,east);
                Rail(x,y,Ridge.Edge(y+36,east),y+36,1);
                if(i%4==2)Lantern(x-side*10,y,0);
            }
            if(side<0)Hall(X(324),840,0,91);
        }
        Group("Gate");
        Tree(756,176,true,1.12f);Tree(221,163,false,.94f);
        for(int side=-1;side<=1;side+=2){
            for(int i=0;i<10;i++){
                float y=356+i*89+Rand(-15,15);
                float edge=Ridge.Edge(y,side>0);
                for(int j=0;j<64;j++){
                    float x=edge+side*Rand(12,345);
                    float z=y+Rand(-48,48);
                    float width=Rand(13,56);
                    float h=Rand(5,30);
                    if(side>0 && z>385 && z<1020){
                        if(j<12)Rock(Ridge.Edge(z,true)+Rand(24,48),z,width*.68f,h+8,0x344c58);
                    }else Rock(x,z,width*.74f,h,0x344c58);
                }
                if(side>0 && i>0 && i<8)continue;
                Tree(edge+side*Rand(80,140),y,side<0?i==1||i==9:i==9,Rand(.78f,1.16f));
                if(i%2==0)Tree(edge+side*230,y+45,false,1.2f);
            }
        }
        // The shelf projects over the valley. Keep the exposed pine roots on solid rock.
        for(int i=0;i<12;i++){
            float x=747+i*19;
            Rock(x,401+19*Sin(i*.7f),52,32,0x395366);
            Rock(x,439+18*Sin(i*.7f),36,23,0x314959);
        }
        Rock(867,457,57,31,0x36555c);
        Rock(697,565,34,19,0x375360);
        Tree(855,422,false,1.28f);
        Tree(770,415,false,.92f);
        Tree(707,563,false,.83f);
        Tree(703,992,true,1.07f);
        Tree(251,699,false,1.32f);
        for(int i=0;i<1800;i++){
            float y=Rand(180,1080);
            float x=Ridge.Edge(y,i%2==0)+Rand(-80,80);
            if(x>Ridge.Edge(y,true)+14 && y>316)continue;
            Box(x,y,.2f,Rand(1,3),Rand(1,2),.3f,0xd99a32,Rand(.55f,1.1f));
        }
        Group("Ginkgo");
        Altar();Group("Seal");
        Retreat();
    }
    [MenuItem("Shoushan/Rebuild courtyard")]
    public static void Bake(){
        const string scenePath="Assets/Gate.unity";
        if(!File.Exists(scenePath))throw new System.Exception("请先恢复山门场景再重建。");
        if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new System.Exception("请先保存当前场景，再重建。");
        var scene=EditorSceneManager.OpenScene(scenePath,OpenSceneMode.Single);
        var old=GameObject.Find("银杏峰");
        if(old)Object.DestroyImmediate(old);
        var game=Object.FindFirstObjectByType<Game>();
        if(!game)throw new System.Exception("山门场景缺少相机");
        var camera=game.GetComponent<Camera>();
        if(!AssetDatabase.IsValidFolder("Assets/Court"))AssetDatabase.CreateFolder("Assets","Court");
        var builder=new CourtBuilder{root=new GameObject("银杏峰")};
        const string path="Assets/Court/Stone.mat";
        builder.mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!builder.mat){
            builder.mat=new Material(Shader.Find("Shoushan/Court"));
            AssetDatabase.CreateAsset(builder.mat,path);
        }
        var paving=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Court/Slate.png");
        if(!paving)throw new System.Exception("Missing courtyard stone texture");
        builder.mat.SetTexture("_Pine",AssetDatabase.LoadAssetAtPath<Texture>("Assets/Court/Pine.png"));
        builder.mat.SetTexture("_Sky",AssetDatabase.LoadAssetAtPath<Texture>("Assets/Court/Clouds.png"));
        builder.mat.SetTexture("_Slate",paving);
        if(builder.mat.GetTexture("_Slate")!=paving)throw new System.Exception("Stone binding failed");
        EditorUtility.SetDirty(builder.mat);
        builder.Construct();
        camera.backgroundColor=C(0xbcdfe6);
        camera.orthographicSize=540f/64;
        camera.transform.rotation=Quaternion.Euler(45,0,0);
        camera.transform.position=-camera.transform.forward*55;
        // Preserve the same node structure as the handed-off scene. Roots and preview instances are
        // authored as ordinary objects here; no temporary prefab can merge another copy into the bake.
        EditorSceneManager.SaveScene(scene,scenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Courtyard saved with "+builder.root.transform.childCount+" generators");
    }
}
