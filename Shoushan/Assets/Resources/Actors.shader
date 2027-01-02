Shader "Shoushan/Actors" {
Properties { _MainTex("Frames",2D)="white"{} }
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent"}
 Pass {
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "../Forest.hlsl"
 sampler2D _MainTex;
 struct V {float4 pos:SV_POSITION; float3 uv:TEXCOORD0; float3 tint:COLOR;};
 V vert(float3 p:POSITION,float3 uv:TEXCOORD0,float3 foot:TEXCOORD1){
    V o;o.pos=TransformObjectToHClip(p);o.uv=uv;
    float light=foot.z>.5?.86:forestLight(foot.xy,_Time.y);
    float warm=saturate(1-length(foot.xy-float2(480,245))/130);
    o.tint=lerp(float3(.64,.76,.9),float3(1.1,1.04,.99),light)+warm*float3(.14,.07,0);
    return o;
 }
 half4 frag(V i):SV_Target{
    if(i.uv.z>5.5){
        half4 body=tex2D(_MainTex,i.uv.xy);
        half3 color=i.uv.z>7.5?half3(1,.83,.28):i.uv.z>6.5?half3(1,.48,.24):half3(.91,.97,1);
        return half4(lerp(body.rgb*i.tint,color,.33),body.a);
    }
    if(i.uv.z>2.5){
        half4 echo=tex2D(_MainTex,i.uv.xy);
        return half4(lerp(half3(.07,.77,.68),echo.rgb,.38),echo.a*(i.uv.z-2)*.16);
    }
    if(i.uv.z>1.5)return half4(.03,.028,.06,.64*saturate(1-length(i.uv.xy*2-1)));
    half4 c=tex2D(_MainTex,i.uv.xy);
    if(i.uv.z>.5)return half4(.04,.047,.10,.38*c.a);
    return half4(c.rgb*i.tint,c.a);
 }
ENDHLSL
 }
}
}