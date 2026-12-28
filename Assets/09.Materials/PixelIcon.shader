Shader "DiceTower/UI/PixelIcon"
{
    Properties
    {
        [PerRendererData] _MainTex ("Icon", 2D) = "white" {}
        _RimStrength ("Rim Strength", Range(0, 1)) = 0.85
        _ReliefStrength ("Relief Strength", Range(0, 2)) = 0.7
        _ShadeStrength ("Shade Strength", Range(0, 1)) = 0.35
        _SheenStrength ("Sheen Strength", Range(0, 1)) = 0.75
        _SheenWidth ("Sheen Width", Range(0.01, 0.4)) = 0.1
        _GlowStrength ("Glow Strength", Range(0, 2)) = 1
        _GlowOpacity ("Glow Opacity", Range(0, 1)) = 0.4
        _LightEvenness ("Light Evenness (dark colors shine as bright as light ones)", Range(0, 1)) = 0

        [Header(CRT)]
        _ScanStrength ("Scanline Strength", Range(0, 0.6)) = 0
        _FringeStrength ("RGB Fringe", Range(0, 1)) = 0
        _FringeTexels ("RGB Fringe Width (texels)", Range(0, 1)) = 0.34
        _RollStrength ("Rolling Band Strength", Range(0, 0.5)) = 0
        _RollSeconds ("Rolling Band Seconds", Range(0.5, 10)) = 3
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            static const float LightSteps = 4;
            static const int GlowDirections = 8;
            static const int GlowReach = 4;
            static const float EvenLightLevel = 0.8;
            static const float ScanlineShare = 0.34;
            static const float RollWidth = 0.22;

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _RimStrength;
            float _ReliefStrength;
            float _ShadeStrength;
            float _SheenStrength;
            float _SheenWidth;
            float _GlowStrength;
            float _GlowOpacity;
            float _LightEvenness;
            float _ScanStrength;
            float _FringeStrength;
            float _FringeTexels;
            float _RollStrength;
            float _RollSeconds;

            struct Attributes
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
                float4 light : TEXCOORD1;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
                float4 light : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                output.uv = input.uv;
                output.light = input.light;
                return output;
            }

            // 글로우를 그리려고 그림보다 넓게 펼친 메시라서, 그림 밖은 투명으로 읽는다.
            half4 SampleTexel(float2 texel)
            {
                float2 uv = (texel + 0.5) * _MainTex_TexelSize.xy;
                float2 inside = step(0, uv) * step(uv, 1);
                return tex2Dlod(_MainTex, float4(uv, 0, 0)) * inside.x * inside.y;
            }

            float HeightOf(half4 texel)
            {
                return texel.a * (0.25 + 0.75 * dot(texel.rgb, half3(0.3, 0.59, 0.11)));
            }

            float QuantizeLight(float value)
            {
                return floor(value * LightSteps + 0.5) / LightSteps;
            }

            float SampleGlow(float2 texel, float2 lightDirection)
            {
                float glow = 0;
                for (int directionIndex = 0; directionIndex < GlowDirections; directionIndex++)
                {
                    float angle = directionIndex * UNITY_TWO_PI / GlowDirections;
                    float2 direction = float2(cos(angle), sin(angle));
                    // 빛이 오는 쪽으로 번진 글로우가 더 밝다.
                    float facing = 0.75 - 0.25 * dot(direction, lightDirection);
                    for (int distance = 1; distance <= GlowReach; distance++)
                    {
                        float falloff = 1 - (distance - 0.5) / GlowReach;
                        glow = max(glow, SampleTexel(texel + round(direction * distance)).a * falloff * falloff * facing);
                    }
                }

                return glow;
            }

            float3 EvenOutLight(float3 light)
            {
                float brightest = max(max(light.r, light.g), max(light.b, 0.001));
                return lerp(light, light / brightest * EvenLightLevel, _LightEvenness);
            }

            // 빨강과 파랑이 좌우로 살짝 어긋난 만큼. 그림 밖으로 번진 색은 알파 없이 더해져 빛처럼 보인다.
            half3 FringeOf(float2 position, half4 icon)
            {
                half4 redShifted = SampleTexel(floor(position + float2(_FringeTexels, 0)));
                half4 blueShifted = SampleTexel(floor(position - float2(_FringeTexels, 0)));
                half3 shifted = half3(redShifted.r * redShifted.a, icon.g * icon.a, blueShifted.b * blueShifted.a);
                return (shifted - icon.rgb * icon.a) * _FringeStrength;
            }

            float CrtBrightness(float2 position)
            {
                float scan = step(frac(position.y), ScanlineShare) * _ScanStrength;
                float height = position.y * _MainTex_TexelSize.y;
                float band = lerp(1 + RollWidth, -RollWidth, frac(_Time.y / _RollSeconds));
                float roll = saturate(1 - abs(height - band) / RollWidth) * _RollStrength;
                return (1 - scan) * (1 + roll);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 position = input.uv.xy * _MainTex_TexelSize.zw;
                float2 texel = floor(position);
                float3 lightColor = EvenOutLight(input.light.rgb);
                half4 icon = SampleTexel(texel);
                half3 color = icon.rgb;
                float isLit = step(0.001, input.light.a);
                float2 lightDirection = float2(cos(input.uv.w), sin(input.uv.w));

                half4 left = SampleTexel(texel + float2(-1, 0));
                half4 right = SampleTexel(texel + float2(1, 0));
                half4 down = SampleTexel(texel + float2(0, -1));
                half4 up = SampleTexel(texel + float2(0, 1));

                float2 slope = float2(HeightOf(left) - HeightOf(right), HeightOf(down) - HeightOf(up));
                float relief = QuantizeLight(dot(slope, lightDirection) * 1.5) * isLit;
                color += lightColor * max(0, relief) * _ReliefStrength;
                color *= 1 + min(0, relief) * _ShadeStrength;

                float2 edge = float2(left.a - right.a, down.a - up.a);
                float rim = QuantizeLight(saturate(dot(edge, lightDirection))) * isLit;
                color = lerp(color, lightColor, rim * _RimStrength);

                float diagonal = (texel.x + texel.y + 1) * 0.5 * _MainTex_TexelSize.x;
                float sheen = step(abs(diagonal - lerp(-0.2, 1.2, input.uv.z)), _SheenWidth) * step(0, input.uv.z) * isLit;
                color = lerp(color, 1, sheen * _SheenStrength);

                float glow = 0;
                if (icon.a < 0.5 && isLit > 0)
                {
                    glow = SampleGlow(texel, lightDirection) * input.light.a * _GlowStrength;
                }

                half3 light = lightColor * glow;
                half3 body = max(0, color * icon.a + FringeOf(position, icon)) * input.color.rgb;
                half4 output = half4((body + light) * CrtBrightness(position), saturate(icon.a + glow * _GlowOpacity));
                return output * input.color.a;
            }
            ENDHLSL
        }
    }
}
