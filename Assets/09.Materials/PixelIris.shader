Shader "DiceTower/UI/PixelIris"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Openness ("Openness", Range(0, 1)) = 1
        _Center ("Center (uv)", Vector) = (0.5, 0.42, 0, 0)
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

            static const float2 Grid = float2(640, 360);
            static const float Widen = 1.45;
            static const float MaxRadius = 330;
            static const float ShadeStep = 13;
            static const float ShadeSteps = 4;

            float _Openness;
            float4 _Center;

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

            half4 frag(Varyings input) : SV_Target
            {
                float2 cell = floor(input.uv * Grid);
                float2 fromCenter = cell + 0.5 - _Center.xy * Grid;
                fromCenter.x /= Widen;

                float checker = fmod(cell.x + cell.y, 2) * 0.5;
                float closed = 1 - _Openness;
                float radius = MaxRadius * _Openness - ShadeStep * (ShadeSteps - 1) * closed;
                float outside = floor((length(fromCenter) - radius) / ShadeStep + 1 + checker);
                float edge = saturate(outside / ShadeSteps);
                float dim = floor(closed * 6 + checker) / 12;
                return half4(0, 0, 0, max(edge, saturate(dim)));
            }
            ENDHLSL
        }
    }
}
