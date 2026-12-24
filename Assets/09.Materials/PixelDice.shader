Shader "DiceTower/PixelDice"
{
    // 통 안 주사위(SpriteRenderer)와 전시대 주사위(UI Image)가 같이 쓴다. _Prism이 1이면 틴트 대신 무지갯빛으로 칠한다.
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _CellSize ("Texels Per Sprite", Float) = 22
        [Toggle] _Prism ("Prism", Float) = 0
        [Toggle] _Halo ("Halo", Float) = 0
        _ScanStrength ("Scanline Strength", Range(0, 0.5)) = 0.12
        _SweepStrength ("CRT Sweep Strength", Range(0, 1)) = 0.3
        _FringeStrength ("RGB Fringe", Range(0, 1)) = 0.45
        _RimStrength ("Neon Rim", Range(0, 1.5)) = 0.55
        _ShadeStrength ("Body Shade", Range(0, 0.6)) = 0.28
        _PrismSpeed ("Prism Speed", Float) = 0.16
        _InkColor ("Prism Ink", Color) = (0.13, 0.05, 0.4, 1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend One OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _CellSize;
            float _Prism;
            float _Halo;
            float _ScanStrength;
            float _SweepStrength;
            float _FringeStrength;
            float _RimStrength;
            float _ShadeStrength;
            float _PrismSpeed;
            half4 _InkColor;

            struct Attributes
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 screen : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                output.uv = input.uv;
                output.screen = ComputeScreenPos(output.position);
                return output;
            }

            half4 SampleCell(float2 cell, float2 local)
            {
                float2 texel = cell * _CellSize + clamp(local, 0, _CellSize - 1) + 0.5;
                return tex2Dlod(_MainTex, float4(texel * _MainTex_TexelSize.xy, 0, 0));
            }

            // 흰빛 사이로 하늘·보라·분홍·금빛이 지나가는 무지개. Linear 색 공간이라 화면에는 이 값보다 밝게 나온다.
            half3 PrismColor(float phase)
            {
                half3 rainbow = 0.5 + 0.5 * cos(UNITY_TWO_PI * (phase + float3(0.0, 0.67, 0.36)));
                half whiteness = 0.5 + 0.5 * sin(UNITY_TWO_PI * phase * 2.3);
                return lerp(half3(0.18, 0.12, 0.5) + rainbow * half3(0.82, 0.62, 0.5), half3(1, 0.98, 1), whiteness * 0.3);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 screen = input.screen.xy / input.screen.w;
                float2 texel = floor(input.uv * _MainTex_TexelSize.zw);
                float2 cell = floor(texel / _CellSize);
                float2 local = texel - cell * _CellSize;
                float2 fromCenter = (local + 0.5) / _CellSize - 0.5;
                float time = _Time.y;
                float drift = dot(screen, float2(1.7, 1.1));

                if (_Halo > 0.5)
                {
                    float glow = SampleCell(cell, local).a * input.color.a * (0.82 + 0.18 * sin(time * 2.6 + drift * 9));
                    float swirl = atan2(fromCenter.y, fromCenter.x) / UNITY_TWO_PI + length(fromCenter) * 0.9 - time * _PrismSpeed * 1.6;
                    half3 prismLight = lerp(_InkColor.rgb, PrismColor(floor(swirl * 14) / 14 + drift), saturate(glow * 1.7));
                    half3 light = lerp(input.color.rgb, prismLight, _Prism);
                    return half4(light * glow, glow * lerp(0.3, 0.75, _Prism));
                }

                half4 sprite = SampleCell(cell, local);
                half3 fringed = half3(SampleCell(cell, local + float2(1, 0)).r, sprite.g, SampleCell(cell, local - float2(1, 0)).b);
                half3 body = lerp(sprite.rgb, fringed, _FringeStrength);
                half brightness = dot(sprite.rgb, half3(0.3, 0.59, 0.11));

                float diagonal = (local.x + local.y) / (2 * _CellSize);
                float phase = floor((diagonal * 1.1 + fromCenter.x * fromCenter.y * 1.6) * 16) / 16 + drift * 1.4 + time * _PrismSpeed;
                half3 prism = lerp(_InkColor.rgb, PrismColor(phase), saturate(body));
                half3 tint = input.color.rgb;
                half3 color = lerp(body * tint, prism, _Prism);

                // 왼쪽 위에서 오는 빛, 세 단계로 끊는다.
                float shade = floor((fromCenter.x - fromCenter.y + 1) * 1.5) / 2;
                color *= 1 - shade * _ShadeStrength * (1 - _Prism * 0.6);

                float2 toEdge = min(local, _CellSize - 1 - local);
                float edge = min(toEdge.x, toEdge.y);
                float rim = step(1, edge) * step(edge, 2) * brightness;
                float saturation = max(tint.r, max(tint.g, tint.b)) - min(tint.r, min(tint.g, tint.b));
                half3 rimLight = lerp(lerp(half3(0.55, 0.85, 1), tint, saturate(saturation * 3)), PrismColor(phase + 0.35), _Prism);
                float pulse = 0.6 + 0.4 * sin(time * 2.2 + drift * 12);
                color += rimLight * rim * _RimStrength * lerp(0.25, 1, max(saturate(saturation * 2), _Prism)) * pulse;

                float scan = fmod(floor(screen.y * 360), 2);
                color *= 1 - scan * _ScanStrength;

                // 화면을 훑고 내려가는 주사선 빛. 더미 전체를 한 줄기로 지나간다.
                float sweep = frac(screen.y + time * 0.22);
                float band = step(sweep, 0.05) + 0.4 * step(sweep, 0.09);
                color += lerp(rimLight, half3(1, 1, 1), 0.4) * band * brightness * _SweepStrength;

                float sheenAt = frac(time * 0.45 + drift) * 3 - 0.6;
                float sheen = step(abs(diagonal - sheenAt), 0.07) * _Prism * brightness;
                color = lerp(color, half3(1, 1, 1), sheen * 0.85);

                float alpha = sprite.a * input.color.a;
                return half4(color * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
