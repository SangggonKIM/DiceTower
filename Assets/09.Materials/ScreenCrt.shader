Shader "DiceTower/ScreenCrt"
{
    Properties
    {
        [Header(Scanline)]
        _ScanlineStrength ("Scanline Strength", Range(0, 0.5)) = 0.08
        _ScanlineCount ("Scanline Count", Range(180, 540)) = 360
        [Header(Color Fringe)]
        _FringePixels ("Fringe At Corner (1080p pixels)", Range(0, 6)) = 1.6
        _FringeStart ("Fringe Start (0 center, 1 corner)", Range(0, 1)) = 0.35
        [Header(Bloom)]
        _BloomStrength ("Bloom Strength", Range(0, 1)) = 0.12
        _BloomThreshold ("Bloom Threshold", Range(0, 1)) = 0.45
        _BloomPixels ("Bloom Radius (1080p pixels)", Range(1, 16)) = 6
        [Header(Screen)]
        _Curvature ("Curvature (0 is flat)", Range(0, 0.3)) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            Name "ScreenCrt"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float _ScanlineStrength;
            float _ScanlineCount;
            float _FringePixels;
            float _FringeStart;
            float _BloomStrength;
            float _BloomThreshold;
            float _BloomPixels;
            float _Curvature;

            static const float ReferenceHeight = 1080;

            half3 ColorAt(float2 uv)
            {
                return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv, 0).rgb;
            }

            half3 GlowAt(float2 uv)
            {
                return max(ColorAt(uv) - _BloomThreshold, 0);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 fromCenter = input.texcoord * 2 - 1;
                fromCenter *= 1 + _Curvature * fromCenter.yx * fromCenter.yx;
                float2 uv = fromCenter * 0.5 + 0.5;
                half isOnScreen = step(max(abs(fromCenter.x), abs(fromCenter.y)), 1);

                float2 pixel = _ScreenParams.y / ReferenceHeight / _ScreenParams.xy;
                float fringe = smoothstep(_FringeStart, 1, length(fromCenter) * 0.7071) * _FringePixels;
                float2 split = normalize(fromCenter + 0.0001) * fringe * pixel;
                half3 color = half3(ColorAt(uv + split).r, ColorAt(uv).g, ColorAt(uv - split).b);

                float2 near = _BloomPixels * pixel;
                half3 glow = GlowAt(uv + near * float2(1, 0)) + GlowAt(uv - near * float2(1, 0))
                    + GlowAt(uv + near * float2(0, 1)) + GlowAt(uv - near * float2(0, 1))
                    + GlowAt(uv + near * float2(1.4, 1.4)) + GlowAt(uv - near * float2(1.4, 1.4))
                    + GlowAt(uv + near * float2(1.4, -1.4)) + GlowAt(uv - near * float2(1.4, -1.4));
                color += glow * 0.125 * _BloomStrength;

                // 줄 간격이 화면 픽셀의 정수배가 아니면 굵기가 다른 줄이 섞여 물결무늬로 보인다.
                float period = max(2, round(_ScreenParams.y / _ScanlineCount));
                float isDarkRow = step(period - 1, fmod(floor(uv.y * _ScreenParams.y), period));
                color *= 1 - isDarkRow * _ScanlineStrength;
                return half4(color * isOnScreen, 1);
            }
            ENDHLSL
        }
    }
}
