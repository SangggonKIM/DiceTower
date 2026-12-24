Shader "DiceTower/UI/CrtScreen"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "black" {}
        _Power ("Power", Range(0, 1)) = 1
        _Curvature ("Curvature", Range(0, 0.3)) = 0.04
        _ColorSplit ("Color split (uv)", Range(0, 0.005)) = 0.0006
        _Glow ("Glow", Range(0, 2)) = 0.6
        _ScanlineCount ("Scanline count", Float) = 360
        _ScanlineDepth ("Scanline depth", Range(0, 1)) = 0.4
        _Vignette ("Vignette", Range(0, 1)) = 0.55
        _Haze ("Screen haze", Color) = (0.022, 0.019, 0.04, 1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One Zero

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            static const float Tau = 6.2831853;
            static const float Aspect = 1.7777778;

            sampler2D _MainTex;
            float _Power;
            float _Curvature;
            float _ColorSplit;
            float _Glow;
            float _ScanlineCount;
            float _ScanlineDepth;
            float _Vignette;
            half4 _Haze;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(float4 vertex : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.uv = uv;
                return output;
            }

            half3 SampleSplit(float2 uv, float split)
            {
                return half3(
                    tex2Dlod(_MainTex, float4(uv.x - split, uv.y, 0, 0)).r,
                    tex2Dlod(_MainTex, float4(uv, 0, 0)).g,
                    tex2Dlod(_MainTex, float4(uv.x + split, uv.y, 0, 0)).b);
            }

            // 렌더 텍스처의 밉맵을 읽어 적은 횟수로 넓게 번지게 한다.
            half3 SampleGlow(float2 uv)
            {
                half3 sum = 0;
                for (int tap = 0; tap < 8; tap++)
                {
                    float angle = (tap + 0.5) * Tau / 8;
                    float2 direction = float2(cos(angle), sin(angle) * Aspect);
                    sum += tex2Dlod(_MainTex, float4(uv + direction * 0.0045, 0, 2)).rgb * 0.6;
                    sum += tex2Dlod(_MainTex, float4(uv + direction * 0.014, 0, 4)).rgb * 0.4;
                }

                return sum / 8;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 fromCenter = input.uv * 2 - 1;
                // 네 변의 한가운데는 화면 끝에 닿고 모서리만 안으로 말리게 나눠 준다.
                fromCenter *= (1 + _Curvature * dot(fromCenter, fromCenter)) / (1 + _Curvature);

                // 켜질 때는 가운데 점 → 가로줄 → 화면 순으로 벌어지고, 꺼질 때는 거꾸로 접힌다.
                float lineWidth = saturate(_Power * 2.5);
                float lineHeight = max(0.004, smoothstep(0.35, 1, _Power));
                float2 beam = fromCenter / float2(max(lineWidth, 0.001), lineHeight);
                float2 uv = beam * 0.5 + 0.5;

                float2 edgeWidth = fwidth(beam) * 1.5;
                float2 insideEdge = saturate((1 - abs(beam)) / max(edgeWidth, 0.0001));
                float inside = insideEdge.x * insideEdge.y * step(0.001, _Power);

                half3 color = SampleSplit(uv, _ColorSplit * (1 + 2 * dot(fromCenter, fromCenter)));
                // 이미 밝은 곳에 빛을 그대로 더하면 도미노 점처럼 하얀 바탕 위의 색이 날아간다.
                half brightness = saturate(max(color.r, max(color.g, color.b)));
                color += SampleGlow(uv) * _Glow * lerp(1, 0.15, brightness) + _Haze.rgb;

                // 화면이 작아 줄 하나가 두 픽셀보다 얇아지면 물결무늬가 생기므로 그만큼 옅게 한다.
                float scanPosition = uv.y * _ScanlineCount;
                float scanStrength = _ScanlineDepth * saturate(2 - fwidth(scanPosition) * 3);
                color *= 1 - scanStrength * (0.5 - 0.5 * cos(scanPosition * Tau + UNITY_PI));

                float rollingBand = frac(uv.y + _Time.y * 0.18);
                color *= 1 + 0.12 * smoothstep(0.85, 1, rollingBand);
                color *= 1 + 0.015 * sin(_Time.y * 90);

                float2 corner = abs(fromCenter);
                color *= 1 - _Vignette * smoothstep(0.35, 1.5, dot(corner, corner));

                float beamHeat = 1 - smoothstep(0.004, 0.3, lineHeight);
                color += half3(0.7, 0.85, 1) * beamHeat * beamHeat;
                return half4(color * inside, 1);
            }
            ENDHLSL
        }
    }
}
