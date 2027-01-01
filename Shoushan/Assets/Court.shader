Shader "Shoushan/Court" {
Properties { _Pine("Pine shadow",2D)="white"{}  _Slate("Stone",2D)="gray"{} _Sky("Clouds",2D)="gray"{} }
SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 sampler2D _Slate, _Sky, _Pine;
 struct Input { float3 pos:POSITION; float4 color:COLOR; };
 struct Vary { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float4 color:COLOR; };
 Vary vert(Input v){
    Vary o; o.world=TransformObjectToWorld(v.pos);o.pos=TransformWorldToHClip(o.world);o.color=v.color;return o;
 }
 #include "Forest.hlsl"
 float glow(float2 p,float rad){return exp(-dot(p,p)/(rad*rad));}
 half4 frag(Vary v):SV_Target{
    float3 p=v.world*32;
    float2 q=float2(p.x+480,270-p.z*.707107);
    bool retreat=p.x>960;
    if(retreat)q.x-=1920;
    float3 c=v.color.rgb;
    int surface=(int)round(v.color.a*255);
    float2 pixel=floor(float2(q.x,q.y-p.y*.7071)*.67);
    float fleck=noise(pixel);
    float mineral=cloud(pixel*float2(.11,.23))*.58+cloud(pixel*.34)*.3+fleck*.12;
    float n=noise(q*.7+p.y*.3)-.5;
    float t=_Time.y;
    float2 a=abs(q-float2(480,245));
    float r=length(a*float2(1,1.414));
    float2 uv=v.pos.xy/_ScaledScreenParams.xy;
    bool floorTop=surface==230;
    if(surface==210 && q.x>590){
        float2 vistaPos=floor(q*.5)*2;
        float2 vista=float2(.58+(vistaPos.x-620)*.00076,saturate(1.04-(vistaPos.y-320)*.00118));
        float3 peaks=tex2D(_Sky,vista).rgb;
        float mist=cloud(floor(q*.5)*2*.009+float2(t*.018,0));
        peaks=lerp(peaks,float3(.72,.84,.88),.11+.26*mist);
        return half4(peaks*float3(.79,.93,1)*(.79-.38*dot(uv-.5,uv-.5)),1);
    }
    float light=saturate(.5+.5*sin((q.x+.72*q.y)*.028)+.23*sin((q.x+.72*q.y)*.067));
    c*=float3(.85,.91,1)+light*float3(.28,.16,.04)+n*.085;
    c+=float3(.23,.096,.01)*exp(-abs(r-83)*.048)*(.84+.16*sin(t*2));
    if(v.color.a<.6)c=lerp(v.color.rgb,float3(1,.92,.55),.15+.12*sin(t*2));
    float2 px=floor(q);
    float grain=cloud(px/6)*.45+cloud(px/21)*.55;
    float2 local=float2(abs(q.x-480),q.y);
    float3 slate=tex2D(_Slate,q*float2(.0034,-.0048)).rgb;
    if(retreat){
        float2 rel=float2(local.x,(q.y-268)*1.414);
        float dist=length(rel);
        c=v.color.rgb*(.81+.31*grain+n*.09);
        if(floorTop)c=(slate*float3(.48,.67,.69)+.02)*(1-.52*smoothstep(195,430,dist+grain*46));
        if(surface==220){
            float streak=cloud(float2(px.x*.35,(p.y+t*85)*.06));
            c=lerp(float3(.15,.48,.63),float3(.72,1,1),streak);
        }
        float pulse=.84+.16*sin(2*t);
        c+=float3(.07,.33,.26)*pulse*(exp(-abs(dist-183)*.093)+exp(-abs(dist-50)*.12));
        float2 lamp=float2(min(abs(local.x-112),abs(local.x-368)),q.y-p.y*.707);
        lamp.y=min(abs(lamp.y-93),abs(lamp.y-459));
        c+=float3(.74,.34,.06)*glow(lamp,21);
        float shaft=cloud(float2((px.x+px.y*.58)*.012+t*.025,1));
        c+=float3(.1,.18,.19)*shaft*saturate(1-q.y/420);
        c*=1.1-.98*dot(uv-.5,uv-.5);
    }else{
    if(q.y<5){
        float2 skyUV=float2(.02+.96*uv.x,.73-uv.y*1.1);
        #if UNITY_UV_STARTS_AT_TOP
        skyUV.y=.73-(1-uv.y)*1.1;
        #endif
        c=tex2D(_Sky,float2(skyUV.x,saturate(skyUV.y))).rgb;
    }else if(floorTop && q.y>134){
        float sun=cloud(px/72+float2(t*.008,0))*.74+cloud(px/18)*.26;
        c=slate*float3( .94,.93,.94)*(.75+.38*sun);
        c+=float3(.16,.096,.03)*light*sun;
        float shade=glow(local-float2(255,186),60)+glow(local-float2(412,406),62);
        shade+=glow(float2(local.x*.28,q.y-146),40)+glow(float2(local.x-458,(q.y-249)*.5),46);
        shade+=.8*glow(float2(local.x-303,(q.y-190)*1.5),16);
        c*=1-saturate(shade*(.76-.55*grain))*.78;
        c+=float3(.3,.139,.031)*(glow(local-float2(314,193),27)+glow(local-float2(186,429),32)+glow(local-float2(106,195),32));
        c*=.49+.51*smoothstep(85,112,r);
        c*=.65+.35*smoothstep(0,22,abs(local.x-217));
        c*=.56+.44*smoothstep(137,176,q.y);
        c=pathSurface(c,px,t)*forestLight(px,t);
        // Flatten the west pine silhouette across the road from its trunk.
        float2 s=px-float2(251,699);
        float2 st=float2(.54+(s.y-.34*s.x)/201,.15+s.x/242);
        float3 branch=tex2D(_Pine,saturate(st)).rgb;
        float canopy=1-smoothstep(.035,.16,min(branch.r,branch.b)-branch.g);
        if(all(st>0) && all(st<1))c*=lerp(float3(1,1,1),float3(.49,.58,.73),canopy*smoothstep(0,44,s.x));
    }else if(!floorTop){
        c*=.89+.14*mineral;
    }
    float2 lamp=float2(local.x,local.y-p.y*.7071);
    float shine=glow(lamp-float2(314,172),16)+glow(lamp-float2(186,411),19)+glow(lamp-float2(106,177),18)+glow(lamp-float2(69,104),19)+glow(lamp-float2(97,124),18);
    c+=float3(.52,.225,.035)*shine*(.95+.05*sin(t*4));
    c+=float3(.06,.45,.35)*glow(lamp-float2(0,207),28)*(.84+.16*sin(t*2));
    if(floorTop && q.y>320){
        float x=local.x;
        float pool=smoothstep(170,250,x+grain*60+18*sin(q.y*.033));
        c*=1-pool*.55;
        float shafts=cloud(px/36+float2(t*.021,0))*.54+cloud(px/10)*.24;
        c+=float3(.09,.06,.025)*smoothstep(.3,.52,shafts)*light;
        c*=.74+.26*smoothstep(.16,.44,shafts);
        float border=abs(x-80);
        c+=float3(.11,.09,.07)*(1-smoothstep(1,2,border));
        c*=1-.35*glow(q-float2(465,980),85);
    }
    if(!floorTop && p.y>2 && q.y>305 && local.x>138 && v.color.a>.6){
        c*=.86+.26*cloud(px*.18);
        c=lerp(c,float3(.23,.35,.44),.28*cloud(px*.013+_Time.y*.014));
    }
    c*=1.05-.62*dot(uv-.5,uv-.5);
    }
    if(surface==180 || surface==190){
        float seam=frac((pixel.y+floor(cloud(pixel*.054)*7)+.16*pixel.x)/8);
        float strata=.72+.16*floor(mineral*3)+.14*step(.86,seam)-.23*step(seam,.14);
        float moss=step(.61,mineral+(surface==190?.14:0));
        float3 patina=lerp(float3(.12,.24,.19),float3(.56,.61,.29),saturate((mineral-.54)*2.6));
        c=lerp(c*strata,patina,moss*(retreat?.23:.65));
        c+=float3(.12,.14,.11)*step(.78,mineral)*step(.65,seam);
    }else if(surface==200){
        float course=frac((q.y-p.y*.23)/7);
        c*=.70+.18*floor(mineral*3)+.26*step(.78,course)-.17*step(course,.15);
        c+=float3(.15,.16,.14)*step(.69,mineral)*step(.7,course);
    }else if(surface==255 && p.y>1){
        c*=.86+.12*floor(mineral*3)+.05*fleck;
    }
    return half4(c,1);
}
ENDHLSL
 }
}
}
