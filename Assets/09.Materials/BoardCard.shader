Shader "DiceTower/UI/BoardCard"
{
    Properties
    {
        [PerRendererData] _MainTex ("Card Sheet", 2D) = "white" {}
        _SheetColumns ("Sheet Columns", Float) = 11
        [Header(Card)]
        _CardColor ("Card Color (alpha is opacity)", Color) = (0.11, 0.043, 0.043, 0.7)
        _EdgeColor ("Edge Color", Color) = (0.45, 0.24, 0.16, 1)
        _TopFadeRows ("Top Fade (sheet pixels)", Range(0, 12)) = 5
        _TopOpacity ("Top Opacity", Range(0, 1)) = 0.35
        [Header(Digit)]
        _InkColor ("Ink Color", Color) = (1, 1, 1, 1)
        _InkGain ("Ink Gain", Range(0.5, 2)) = 1
        [Header(Glow)]
        _HaloColor ("Halo Color", Color) = (1, 1, 1, 1)
        _HaloStrength ("Halo Strength", Range(0, 1)) = 0.6
        _HaloFalloff ("Halo Falloff", Range(0.3, 4)) = 1.4
        _HaloBreath ("Halo Breath", Range(0, 1)) = 0.3
        _HaloBreathSeconds ("Halo Breath Seconds", Float) = 2.4
        [Header(CRT)]
        _ScanlineStrength ("Scanline Strength", Range(0, 1)) = 0.2
        _ColorSplit ("Color Split (sheet pixels)", Range(0, 1)) = 0.35
        _Flicker ("Flicker", Range(0, 0.5)) = 0.05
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

            static const int GlowReach = 4;

            // 시트에서 숫자는 흰색·회색, 카드는 어두운 초록이라 빨강 값만으로 숫자를 가려낸다.
            static const half InkThreshold = 0.4;
            // 카드 위아래 가장자리 줄은 카드 면보다 밝은 초록이다.
            static const half EdgeThreshold = 0.1;

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _SheetColumns;
            half4 _CardColor;
            half4 _EdgeColor;
            float _TopFadeRows;
            half _TopOpacity;
            half4 _InkColor;
            half _InkGain;
            half4 _HaloColor;
            half _HaloStrength;
            half _HaloFalloff;
            half _HaloBreath;
            float _HaloBreathSeconds;
            half _ScanlineStrength;
            float _ColorSplit;
            half _Flicker;

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(float4 vertex : POSITION, half4 color : COLOR, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.color = color;
                output.uv = uv;
                return output;
            }

            // 옆 카드의 숫자가 빛에 섞이지 않게 같은 칸 안에서만 읽는다.
            half InkAt(float2 texel, float column)
            {
                float2 uv = (floor(texel) + 0.5) * _MainTex_TexelSize.xy;
                half isSameCard = step(abs(floor(uv.x * _SheetColumns) - column), 0.5) * step(0, uv.y) * step(uv.y, 1);
                return step(InkThreshold, tex2Dlod(_MainTex, float4(uv, 0, 0)).r) * isSameCard;
            }

            half HaloAt(float2 texel, float column)
            {
                half halo = 0;
                for (int y = -GlowReach; y <= GlowReach; y++)
                {
                    for (int x = -GlowReach; x <= GlowReach; x++)
                    {
                        half nearness = saturate(1 - length(float2(x, y)) / (GlowReach + 1));
                        halo = max(halo, InkAt(texel + float2(x, y), column) * nearness);
                    }
                }

                return pow(halo, _HaloFalloff);
            }

            half CrtBrightness(float row)
            {
                half darkLine = step(0.5, frac(row * 0.5));
                half band = pow(0.5 + 0.5 * cos((row / 27 + _Time.y * 0.45) * 6.2832), 8);
                half tremble = sin(_Time.y * 47) * sin(_Time.y * 13.7);
                return 1 - _ScanlineStrength * darkLine + _Flicker * (band * 2 + tremble);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 texel = input.uv * _MainTex_TexelSize.zw;
                float column = floor(input.uv.x * _SheetColumns);
                half4 card = tex2D(_MainTex, input.uv);
                float2 split = float2(_ColorSplit, 0);
                half3 ink = half3(InkAt(texel + split, column), InkAt(texel, column), InkAt(texel - split, column));

                half breath = 1 - _HaloBreath * (0.5 + 0.5 * sin(_Time.y / _HaloBreathSeconds * 6.2832));
                half halo = HaloAt(texel, column) * _HaloStrength * breath;
                half isInk = step(InkThreshold, card.r);
                half isEdge = step(EdgeThreshold, card.g) * (1 - isInk);
                half4 panel = lerp(_CardColor, _EdgeColor, isEdge);
                // 뒤에 걸린 스프링이 비치도록 고리 쪽으로 갈수록 옅어진다.
                float rowFromTop = _MainTex_TexelSize.w - 1 - floor(texel.y);
                panel.a *= lerp(_TopOpacity, 1, saturate(rowFromTop / max(_TopFadeRows, 0.001)));
                half opacity = max(lerp(panel.a, 1, halo), max(ink.r, max(ink.g, ink.b)));
                half3 lit = lerp(panel.rgb * panel.a, _HaloColor.rgb, halo);
                half3 inkColor = _InkColor.rgb * _InkGain * lerp(1, card.g, isInk);
                lit = lerp(lit, inkColor, ink) * CrtBrightness(floor(texel.y));
                return half4(lit * input.color.rgb, opacity) * card.a * input.color.a;
            }
            ENDHLSL
        }
    }
}
