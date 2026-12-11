sampler uImage0 : register(s0);

float uTime;
float uDrillIntensity;
float4 uCoreColor;
float4 uMidColor;
float4 uEdgeColor;

float4 MainPS(float4 sampleColor : COLOR0, float2 coords : TEXCOORD0) : COLOR0
{
    float distFromCenter = abs(coords.y - 0.5) * 2.0;

    float wave1 = sin(coords.x * 16.0 + uTime * 28.0) * 0.11;
    float wave2 = sin(coords.x * 34.0 + uTime * 46.0 + coords.y * 6.0) * 0.06;
    float turbulence = (wave1 + wave2) * (1.0 - coords.x * 0.45);

    float coneRadius = lerp(0.06, 1.0, pow(coords.x, 0.6)) + turbulence;
    float normalizedDist = saturate(distFromCenter / max(coneRadius, 0.05));

    float outerGlow = pow(1.0 - normalizedDist, 1.8);
    float midFlame = smoothstep(0.68, 0.18, normalizedDist);

    float hotCore = smoothstep(0.28 + uDrillIntensity * 0.14, 0.02, normalizedDist)
                  * smoothstep(0.22, 0.85, coords.x);

    float machDiamonds = (sin(coords.x * 26.0 + uTime * 34.0) * 0.5 + 0.5)
                       * smoothstep(0.35, 0.92, coords.x);
    hotCore = saturate(hotCore + machDiamonds * (1.0 - normalizedDist) * 0.35);

    float tailFade = smoothstep(0.0, 0.28, coords.x);
    float nozzleFade = smoothstep(1.0, 0.92, coords.x);

    float3 finalRGB = lerp(uEdgeColor.rgb, uMidColor.rgb, midFlame);
    finalRGB = lerp(finalRGB, uCoreColor.rgb, hotCore);

    float finalAlpha = outerGlow * tailFade * nozzleFade;
    float brightness = 1.0 + uDrillIntensity * 0.5;

    return float4(finalRGB * finalAlpha * brightness, finalAlpha) * sampleColor;
}

technique Technique1
{
    pass DragonPiercerTrailPass
    {
        PixelShader = compile ps_3_0 MainPS();
    }
}
