Shader "DiceTower/UI/PixelFire"
{
    Properties
    {
        [PerRendererData] _MainTex ("Unused", 2D) = "white" {}
        _GridSize ("Pixel Grid (columns, rows)", Vector) = (97, 37, 0, 0)
        _FramesPerSecond ("Frames Per Second", Float) = 15
        _RiseSpeed ("Rise Speed", Float) = 1.9
        _Turbulence ("Turbulence", Range(0, 2)) = 1.15
        _OuterColor ("Outer Color", Color) = (0.62, 0.05, 0.2, 0.85)
        _MiddleColor ("Middle Color", Color) = (1, 0.25, 0.08, 0.95)
        _InnerColor ("Inner Color", Color) = (1, 0.62, 0.1, 1)
        _CoreColor ("Core Color", Color) = (1, 0.93, 0.55, 1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            // 시간이 커지면 WebGL의 float 정밀도로 노이즈가 뭉개져서 이 주기로 되돌린다. 노이즈 격자와 같은 주기라 이음매가 없다.
            static const float NoisePeriod = 64;

            float2 _GridSize;
            float _FramesPerSecond;
            float _RiseSpeed;
            float _Turbulence;
            half4 _OuterColor;
            half4 _MiddleColor;
            half4 _InnerColor;
            half4 _CoreColor;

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

            half4 frag(Varyings input) : SV_Target
            {
                float2 pixel = floor(input.uv * _GridSize);
                float height = (pixel.y + 0.5) / _GridSize.y;
                float side = (pixel.x + 0.5) / _GridSize.x;
                float time = floor(_Time.y * _FramesPerSecond) / _FramesPerSecond;
                float rise = fmod(time * _RiseSpeed, NoisePeriod);

                float tongue = noise(float2(pixel.x * 0.13, rise * 1.0 + 7));
                float edge = saturate(min(side, 1 - side) * 14);
                float top = input.strength * (0.55 + 0.75 * tongue) * lerp(0.45, 1, edge);
                float flicker = noise(float2(pixel.x * 0.17, height * 5 - rise)) * 0.65
                    + noise(float2(pixel.x * 0.36 + 31, height * 9 - rise * 2)) * 0.35;
                float heat = 1 - height / max(top, 0.001) + (flicker - 0.5) * _Turbulence;

                clip(min(heat, input.strength - 0.02));
                half4 fire = heat < 0.28 ? _OuterColor : heat < 0.68 ? _MiddleColor : heat < 1.02 ? _InnerColor : _CoreColor;
                return fire;
            }
            ENDHLSL
        }
    }
}
