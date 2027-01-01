Shader "Shoushan/Foliage" {
Properties { _MainTex("Tree",2D)="white" {} }
SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 sampler2D _MainTex;
 struct V {float4 pos:SV_POSITION; float2 uv:TEXCOORD0;float3 world:TEXCOORD1;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0){
    V o; o.world=TransformObjectToWorld(p);
    o.pos=TransformWorldToHClip(o.world);o.uv=uv;return o;
 }
 half4 frag(V i):SV_Target{
    float2 uv=i.uv;
    uv.x+=.004*sin(_Time.y*1.5+i.world.x*1.5+uv.y*9)*uv.y;
    float2 snapped=(floor(uv*112)+.5)/112;
    float3 c=tex2Dlod(_MainTex,float4(snapped,0,1.7)).rgb;
    clip(.085-(min(c.r,c.b)-c.g));
    c.b=min(c.b,c.g+.028);
    c.r=min(c.r,max(c.g*2.5,c.r-1.5*max(0,c.b-c.g)));
    c=lerp(c*float3(.61,.72,.87),c*float3(1.16,1.08,.95),smoothstep(.06,.92,i.uv.y));
    c+=float3(.025,.047,.085)*(1-c.g);
    c=lerp(c,floor(c*14+.5)/14,.68);
    return half4(c,1);
 }
ENDHLSL
 }
}
}
