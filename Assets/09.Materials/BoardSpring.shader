Shader "DiceTower/UI/BoardSpring"
{
    Properties
    {
        [PerRendererData] _MainTex ("Spring", 2D) = "white" {}
        [Header(Glow)]
        _HaloColor ("Halo Color", Color) = (1, 0.78, 0.32, 1)
        _HaloStrength ("Halo Strength", Range(0, 1)) = 0.45
        _HaloBreath ("Halo Breath", Range(0, 1)) = 0.3
        _HaloBreathSeconds ("Halo Breath Seconds", Float) = 2.4
        [Header(Sheen)]
        _SheenStrength ("Sheen Strength", Range(0, 1)) = 0.8
        _SheenSeconds ("Sheen Seconds", Float) = 3.2
        _SheenLength ("Sheen Gap (canvas units)", Float) = 420
        _SheenWidth ("Sheen Width (canvas units)", Float) = 26
        [Header(CRT)]
        _ScanlineStrength ("Scanline Strength", Range(0, 1)) = 0.16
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

            static const int GlowReach = 2;

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            half4 _HaloColor;
            half _HaloStrength;
            half _HaloBreath;
            float _HaloBreathSeconds;
            half _SheenStrength;
            float _SheenSeconds;
            float _SheenLength;
            float _SheenWidth;
            half _ScanlineStrength;
            half _Flicker;

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 place : TEXCOORD1;
            };

            Varyings vert(float4 vertex : POSITION, half4 color : COLOR, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.color = color;
                output.uv = uv;
                output.place = vertex.xy;
                return output;
            }

            half HaloAt(float2 texel)
            {
                half halo = 0;
                for (int y = -GlowReach; y <= GlowReach; y++)
                {
                    for (int x = -GlowReach; x <= GlowReach; x++)
                    {
                        float2 uv = (floor(texel) + float2(x, y) + 0.5) * _MainTex_TexelSize.xy;
                        half nearness = saturate(1 - length(float2(x, y)) / (GlowReach + 1));
                        halo = max(halo, tex2Dlod(_MainTex, float4(saturate(uv), 0, 0)).a * nearness);
                    }
                }

                return halo * halo;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 texel = input.uv * _MainTex_TexelSize.zw;
                half4 spring = tex2D(_MainTex, input.uv);
                half breath = 1 - _HaloBreath * (0.5 + 0.5 * sin(_Time.y / _HaloBreathSeconds * 6.2832));
                half halo = HaloAt(texel) * _HaloStrength * breath;

                float sheenDistance = frac((input.place.x + input.place.y) / _SheenLength - _Time.y / _SheenSeconds) * _SheenLength;
                half sheen = step(sheenDistance, _SheenWidth) * _SheenStrength;
                half3 metal = lerp(spring.rgb, 1, sheen);
                halo = saturate(halo * (1 + sheen));

                half darkLine = step(0.5, frac(floor(texel.y) * 0.5));
                half tremble = sin(_Time.y * 47) * sin(_Time.y * 13.7);
                half crt = 1 - _ScanlineStrength * darkLine + _Flicker * tremble;
                half3 lit = lerp(_HaloColor.rgb * halo, metal, spring.a) * crt;
                return half4(lit * input.color.rgb, lerp(halo, 1, spring.a)) * input.color.a;
            }
            ENDHLSL
        }
    }
}
