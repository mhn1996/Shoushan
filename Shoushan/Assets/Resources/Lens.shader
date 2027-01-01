Shader "Shoushan/Lens" {
Properties { _SceneDepth("World depth",2D)="white"{} _MainTex("Scene",2D)="white"{} _DepthMode("Depth inspection",Float)=0 _Near("Near",Float)=.3 _Far("Far",Float)=1000 }
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline"}
 Pass {
 Cull Off ZWrite Off ZTest Always
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 sampler2D _MainTex;
 TEXTURE2D_FLOAT(_SceneDepth);
 float2 _Hero;
 float _DepthMode,_Near,_Far;
 struct V {float4 pos:SV_POSITION; float2 uv:TEXCOORD0;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0){
    V o; o.pos=TransformObjectToHClip(p);o.uv=uv;return o;
 }
 float3 sampleScene(float2 uv,float level){return tex2Dlod(_MainTex,float4(uv,0,level)).rgb;}
 half4 frag(V i):SV_Target{
    float2 uv=i.uv,delta=uv-.5;
    float raw=SAMPLE_TEXTURE2D_LOD(_SceneDepth,sampler_PointClamp,uv,0).r;
    #if UNITY_REVERSED_Z
    raw=1-raw;
    #endif
    float z=(_Near*_Far)/lerp(_Far,_Near,raw);
    if(_DepthMode>.5) return half4(saturate((z-28)/25).xxx,1);
    float focus=1.95*smoothstep(42,54,z)+1.15*(1-smoothstep(28,33,z));
    if(_DepthMode<-.5)focus=0;
    float2 hero=_Hero; // Game supplies a viewport point from the actual scene camera, already in shader UV order.
    focus*=smoothstep(.075,.18,length((uv-hero)*float2(1.778,1)));
    float3 c=sampleScene(uv,focus);
    float3 glow=sampleScene(uv,3)*.65+sampleScene(uv,5)*.35;
    c+=max(glow-.48,0)*float3(.38,.32,.21);
    c=lerp(c,c*c*(3-2*c),.23);
    c*=1.06-.7*dot(delta,delta);
    return half4(c,1);
 }
 ENDHLSL
 }
}
}
