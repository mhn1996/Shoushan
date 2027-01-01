 float noise(float2 p){return frac(52.982*frac(dot(floor(p),float2(.06711,.005837))));}
 float cloud(float2 p){
    float2 f=frac(p);p=floor(p); f=f*f*(3-2*f);
    return lerp(lerp(noise(p),noise(p+float2(1,0)),f.x),lerp(noise(p+float2(0,1)),noise(p+1),f.x),f.y);
 }
float forestLight(float2 q, float t) {
    float2 w = q - float2(480.0, 0.0);
    float wind = 0.35 * sin(t * 0.55 + q.y * 0.008) + 0.18 * sin(t * 1.1 + q.y * 0.021 + 2.3);
    float2 s = float2(q.x - 300.0 - wind * 26.0, q.y);
    float c1 = cloud(float2(s.x * 0.016 + s.y * 0.0055, s.y * 0.014));
    float c2 = cloud(float2(s.x * 0.031 + s.y * 0.010 + 7.1, s.y * 0.029 + 3.7));
    float c3 = cloud(float2(s.x * 0.067 + s.y * 0.020 + 13.4, s.y * 0.058 + 1.9));
    float c4 = cloud(float2(s.x * 0.135 + s.y * 0.041 + 21.7, s.y * 0.11 + 5.3));
    float colMask = (1-smoothstep(430,760,q.x)) * smoothstep(120.0, 235.0, q.x);
    float canopy = c1 * 0.52 + c2 * 0.30 + c3 * 0.22 + c4 * 0.14;
    float pore = smoothstep(0.30, 0.62, c3 * 0.6 + c4 * 0.5);
    canopy *= (0.55 + 0.45 * pore);
    float reach = smoothstep(0.0, 1.0, (q.x - 235.0) / 525.0);
    float shadow = saturate(canopy * colMask * (1.0 - 0.55 * reach));
    float center = 1.0 - smoothstep(60.0, 190.0, abs(q.x - 480.0));
    shadow *= (1.0 - 0.42 * center);
    float2 e = float2((q.x - 480.0) / 150.0, (q.y - 260.0) / 62.0);
    float eye = saturate(1.0 - dot(e, e));
    shadow *= (1.0 - 0.72 * eye);
    float yMask = smoothstep(60.0, 175.0, q.y) * (1-smoothstep(1020,1180,q.y));
    shadow *= lerp(0.35, 1.0, yMask);
    shadow *= 0.78 + 0.30 * cloud(q * 0.0042 + float2(t * 0.03, 11.0));
    return lerp(1.0, 0.46, smoothstep(.12,.53,shadow));
}
float3 pathSurface(float3 stone, float2 q, float t) {
    float xc = abs(q.x - 480.0);
    float edge = 165.0;
    float wob = cloud(q * 0.0125 + float2(0.0, 4.3)) - 0.5;
    float edgeNoise = edge + wob * 34.0;
    float outer = smoothstep(edgeNoise - 46.0, edgeNoise + 16.0, xc);
    float yEdge = smoothstep(150.0, 178.0, q.y) * (1-smoothstep(1098,1125,q.y));
    float soilN = cloud(q * 0.019 + float2(0.0, 0.0));
    float grassN = cloud(q * 0.041 + float2(13.0, 6.0)) * 0.65 + cloud(q * 0.089 + 3.0) * 0.35;
    float grassMask = smoothstep(0.42, 0.72, grassN);
    float3 soil = float3(0.34, 0.27, 0.19) * (0.75 + 0.35 * soilN);
    float3 grass = float3(0.27, 0.40, 0.21) * (0.72 + 0.42 * grassN);
    float3 verge = lerp(soil, grass, grassMask * 0.85);
    float pebble = smoothstep(0.70, 0.86, cloud(q * 0.16 + 2.0));
    float3 pebCol = float3(0.47, 0.45, 0.40) * (0.62 + 0.5 * cloud(q * 0.55));
    verge = lerp(verge, pebCol, pebble * 0.55 * outer);
    float leafN = cloud(q * 0.115 + float2(0.0, 9.0));
    float leaf = smoothstep(0.855, 0.945, leafN) * smoothstep(0.35, 0.75, cloud(q * 0.30 + 5.0));
    float3 leafCol = float3(0.86, 0.66, 0.24) * (0.8 + 0.3 * leafN);
    float cover = outer * yEdge;
    float3 base = lerp(stone, verge, cover * 0.82);
    base = lerp(base, leafCol, leaf * cover * 0.85);
    return base*(1-.10*outer);
}