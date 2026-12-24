Shader "DiceTower/UI/PixelFire"
{
    Properties
    {
        [PerRendererData] _MainTex ("Unused", 2D) = "white" {}
        _GridSize ("Pixel Grid (columns, rows)", Vector) = (140, 57, 0, 0)
        _PanelCells ("Burning Panel (left, bottom, right, top cell)", Vector) = (9, 8, 131, 32)
        _FlameCells ("Full Flame (cells above the panel)", Float) = 15.5
        _FramesPerSecond ("Frames Per Second", Float) = 24
        _RiseSpeed ("Rise Speed", Float) = 2.6
        _Billow ("Billow", Range(0, 3)) = 1.1
        _Spikes ("Spikes", Range(0, 4)) = 2.1
        _BaseColor ("Base Color", Color) = (0.94, 0.17, 0.24, 1)
        _MiddleColor ("Middle Color", Color) = (1, 0.43, 0.13, 1)
        _InnerColor ("Inner Color", Color) = (1, 0.79, 0.24, 1)
        _TipColor ("Tip Color", Color) = (1, 0.97, 0.76, 1)
        _GlowColor ("Glow Color", Color) = (1, 0.36, 0.12, 0.3)
        _GlowCells ("Glow Reach (cells)", Float) = 7
        _PanelCover ("Panel Cover", Range(0, 1)) = 0.35
        _PanelFadeCells ("Panel Fade (cells below the flame)", Float) = 7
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

            // 시간이 커지면 WebGL의 float 정밀도로 노이즈가 뭉개져서 주기를 두고 되돌린다. 노이즈 격자가 이 주기로 반복돼서 이음매가 없다.
            static const float NoisePeriod = 64;
            // 이 세기까지는 불덩어리가 패널 바닥에서 차오르고, 그 뒤로는 불길만 커진다.
            static const float FilledStrength = 0.3;

            float2 _GridSize;
            float4 _PanelCells;
            float _FlameCells;
            float _FramesPerSecond;
            float _RiseSpeed;
            float _Billow;
            float _Spikes;
            half4 _BaseColor;
            half4 _MiddleColor;
            half4 _InnerColor;
            half4 _TipColor;
            half4 _GlowColor;
            float _GlowCells;
            float _PanelCover;
            float _PanelFadeCells;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float strength : TEXCOORD1;
            };

            Varyings vert(float4 vertex : POSITION, float2 uv : TEXCOORD0, float4 color : COLOR)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.uv = uv;
                output.strength = color.a;
                return output;
            }

            float hash(float2 cell)
            {
                cell.y = cell.y - floor(cell.y / NoisePeriod) * NoisePeriod;
                float3 p = frac(float3(cell.xyx) * 0.1031);
                p += dot(p, p.yzx + 33.33);
                return frac((p.x + p.y) * p.z);
            }

            float noise(float2 p)
            {
                float2 cell = floor(p);
                float2 blend = frac(p);
                blend = blend * blend * (3 - 2 * blend);
                float bottom = lerp(hash(cell), hash(cell + float2(1, 0)), blend.x);
                float top = lerp(hash(cell + float2(0, 1)), hash(cell + float2(1, 1)), blend.x);
                return lerp(bottom, top, blend.y);
            }

            half3 pickFireColor(float warmth)
            {
                half3 color = lerp(_BaseColor.rgb, _MiddleColor.rgb, smoothstep(0, 0.32, warmth));
                color = lerp(color, _InnerColor.rgb, smoothstep(0.26, 0.62, warmth));
                return lerp(color, _TipColor.rgb, smoothstep(0.62, 1, warmth));
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 cell = floor(input.uv * _GridSize);
                float strength = input.strength;
                float rise = fmod(floor(_Time.y * _FramesPerSecond) / _FramesPerSecond * _RiseSpeed, NoisePeriod * 2);

                float filled = smoothstep(0, FilledStrength, strength);
                float lift = cell.y - lerp(_PanelCells.y, _PanelCells.w, filled);
                float across = (cell.x - _PanelCells.x) / (_PanelCells.z - _PanelCells.x) * 2 - 1;
                float outside = max(max(_PanelCells.x - cell.x, cell.x - _PanelCells.z), 0);

                float mound = 1 - 0.45 * pow(saturate(abs(across)), 4);
                float swell = 0.65 + 0.7 * noise(float2(cell.x * 0.06 + 11, rise * 0.5));
                float flameTop = max(_FlameCells * pow(strength, 0.75) * mound * swell, 0.001);
                float height = max(lift, 0) / flameTop;

                // 넓은 일렁임이 몸통을, 가로로 촘촘하고 세로로 늘어진 무늬가 뾰족한 불길 끝과 떨어져 나가는 불티를 만든다.
                float bend = noise(float2(cell.x * 0.1 + 3.1, lift * 0.08 - rise)) - 0.5;
                float billow = noise(float2(cell.x * 0.14 + bend * 1.6, lift * 0.06 - rise)) - 0.5;
                float spike = noise(float2(cell.x * 0.36 + bend * 3 + 41, lift * 0.075 - rise)) - 0.5;
                float raggedness = saturate(height * 1.5) * (0.55 + 0.45 * height);
                float body = 1.12 - height + (billow * _Billow + spike * _Spikes) * raggedness - outside * 0.6;

                if (body > 0 && cell.y >= _PanelCells.y && strength > 0.01)
                {
                    float warmth = saturate(max(lift, 0) / (_FlameCells * 1.35) + (billow * 0.55 + spike * 0.12) * saturate(lift * 0.15));
                    // 불길 밑의 간판 그림과 전구가 비쳐 보이게 안쪽은 옅게 덮는다.
                    float cover = lerp(_PanelCover, 1, saturate(1 + lift / _PanelFadeCells));
                    return half4(pickFireColor(warmth) * cover, cover);
                }

                float2 gap = float2(outside, max(max((lift - flameTop * 0.6) * 1.5, _PanelCells.y - cell.y), 0));
                float glow = saturate(1 - length(gap) / _GlowCells);
                glow *= glow * _GlowColor.a * filled;
                return half4(_GlowColor.rgb * glow, glow * 0.2);
            }
            ENDHLSL
        }
    }
}
