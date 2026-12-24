Shader "DiceTower/UI/PixelButtonLight"
{
    Properties
    {
        [PerRendererData] _MainTex ("Light Map (RG travel, B gold, A rim)", 2D) = "black" {}
        _RimColor ("Rim Color", Color) = (1, 1, 1, 1)
        _RimLapSeconds ("Rim Lap Seconds", Float) = 2.6
        _RimTail ("Rim Tail (lap ratio)", Range(0.01, 0.5)) = 0.16
        _GoldColor ("Gold Color", Color) = (1, 0.78, 0.3, 1)
        _GoldStrength ("Gold Strength", Range(0, 1)) = 0.6
        _GoldBreathSeconds ("Gold Breath Seconds", Float) = 2.2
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

            static const float RimSteps = 5;
            static const float GoldSteps = 6;
            static const float GoldRipples = 3;

            sampler2D _MainTex;
            half4 _RimColor;
            half4 _GoldColor;
            float _RimLapSeconds;
            float _RimTail;
            float _GoldStrength;
            float _GoldBreathSeconds;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float visibility : TEXCOORD1;
            };

            Varyings vert(float4 vertex : POSITION, float2 uv : TEXCOORD0, float4 color : COLOR)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.uv = uv;
                output.visibility = color.a;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float4 map = tex2D(_MainTex, input.uv);
                float travel = (floor(map.r * 255 + 0.5) * 256 + floor(map.g * 255 + 0.5)) / 65536;

                float behindHead = frac(_Time.y / _RimLapSeconds - travel);
                float rim = map.a * ceil(saturate(1 - behindHead / _RimTail) * RimSteps) / RimSteps;

                float breath = 0.5 + 0.5 * sin(_Time.y / _GoldBreathSeconds * UNITY_TWO_PI);
                float ripple = 0.5 + 0.5 * sin((travel * GoldRipples - _Time.y / _GoldBreathSeconds * 0.5) * UNITY_TWO_PI);
                float gold = map.b * _GoldStrength * lerp(0.25, 1, breath * 0.5 + ripple * 0.5);
                gold = floor(gold * GoldSteps * 2 + 0.5) / (GoldSteps * 2);

                half3 light = _RimColor.rgb * rim + _GoldColor.rgb * gold * (1 - rim);
                return half4(light, rim) * input.visibility;
            }
            ENDHLSL
        }
    }
}
