Shader "DiceTower/UI/PixelArc"
{
    // 게이지 그림 공용. 아래 가운데를 중심으로 _FromTurn~_ToTurn(왼쪽 끝 0, 오른쪽 끝 180)만 도트 단위로 남기고, 브라운관처럼 주사선과 RGB 번짐을 얹는다.
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        [Toggle] _HasArc ("Cut By Arc", Float) = 0
        _FromTurn ("From Turn", Float) = 0
        _ToTurn ("To Turn", Float) = 180
        _DividerColor ("Divider At From (alpha 0 = none)", Color) = (1, 0.95, 0.8, 0)
        _DividerWidth ("Divider Width (texels)", Float) = 1
        _Brightness ("Brightness", Range(1, 3)) = 1
        _ScanStrength ("Scanline Strength", Range(0, 0.6)) = 0.22
        _FringeStrength ("RGB Fringe", Range(0, 1)) = 0.35
        _SweepStrength ("CRT Sweep Strength", Range(0, 1)) = 0.22
        _Flicker ("Flicker", Range(0, 0.3)) = 0.05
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

            static const float DegreesPerRadian = 57.29578;
            // 도트 한 칸이 1080p의 3px이다.
            static const float ScreenCells = 360;

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _HasArc;
            float _FromTurn;
            float _ToTurn;
            half4 _DividerColor;
            float _DividerWidth;
            float _Brightness;
            float _ScanStrength;
            float _FringeStrength;
            float _SweepStrength;
            float _Flicker;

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

            half4 SampleTexel(float2 texel)
            {
                return tex2Dlod(_MainTex, float4((texel + 0.5) * _MainTex_TexelSize.xy, 0, 0));
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 texel = floor(input.uv * _MainTex_TexelSize.zw);
                half4 sprite = SampleTexel(texel);
                half3 color = sprite.rgb;
                half left = SampleTexel(texel - float2(1, 0)).b;
                half right = SampleTexel(texel + float2(1, 0)).r;
                color = lerp(color, half3(right, color.g, left), _FringeStrength * sprite.a);
                float alpha = sprite.a;

                if (_HasArc > 0.5)
                {
                    float2 fromCenter = texel + 0.5 - float2(_MainTex_TexelSize.z * 0.5, 0);
                    float turn = 180 - atan2(fromCenter.y, fromCenter.x) * DegreesPerRadian;
                    alpha *= step(_FromTurn, turn) * step(turn, _ToTurn);
                    float fromDivider = (turn - _FromTurn) / DegreesPerRadian * length(fromCenter);
                    color = lerp(color, _DividerColor.rgb, step(fromDivider, _DividerWidth) * _DividerColor.a);
                }

                color *= input.color.rgb * _Brightness;

                float2 screen = input.screen.xy / input.screen.w;
                color *= 1 - fmod(floor(screen.y * ScreenCells), 2) * _ScanStrength;
                float sweep = frac(screen.y * 2.4 + _Time.y * 0.55);
                color += color * (step(sweep, 0.06) + 0.4 * step(sweep, 0.11)) * _SweepStrength;
                color *= 1 - _Flicker * step(0.5, frac(_Time.y * 11));

                alpha *= input.color.a;
                return half4(color * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
