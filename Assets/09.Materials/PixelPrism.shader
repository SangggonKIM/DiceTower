Shader "DiceTower/PixelPrism"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _BandCells ("Rainbow Width (sprite pixels)", Float) = 34
        _ColorSteps ("Color Steps", Float) = 12
        _FlowSpeed ("Flow Speed (rainbows per second)", Float) = 0.35
        _Saturation ("Saturation", Range(0, 1)) = 0.72
        _GlintStrength ("Glint Strength", Range(0, 1)) = 0.75
        _GlintWidth ("Glint Width", Range(0, 0.5)) = 0.1
        _GlintSeconds ("Glint Seconds", Float) = 2.4

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "CanUseSpriteAtlas" = "True" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _BandCells;
            float _ColorSteps;
            float _FlowSpeed;
            half _Saturation;
            half _GlintStrength;
            half _GlintWidth;
            float _GlintSeconds;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                half alpha : TEXCOORD1;
            };

            Varyings vert(float4 vertex : POSITION, float2 uv : TEXCOORD0, half4 color : COLOR)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.uv = uv;
                output.alpha = color.a;
                return output;
            }

            half3 pickRainbow(float hue)
            {
                half3 wave = saturate(abs(frac(hue + float3(0, 2.0 / 3, 1.0 / 3)) * 6 - 3) - 1);
                return lerp(1, wave, _Saturation);
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 sprite = tex2D(_MainTex, input.uv);
                float2 cell = floor(input.uv * _MainTex_TexelSize.zw);
                float diagonal = (cell.x + cell.y) / _BandCells;
                float hue = floor((diagonal - _Time.y * _FlowSpeed) * _ColorSteps) / _ColorSteps;

                // 화면을 스치는 흰 빛. 무지개와 엇갈리게 반대 대각선으로 지나간다.
                float sweep = frac((cell.x - cell.y) / (_BandCells * 3) - _Time.y / _GlintSeconds);
                half glint = step(sweep, _GlintWidth) * _GlintStrength;

                half3 body = sprite.rgb * lerp(pickRainbow(hue), 1, glint);
                half alpha = sprite.a * input.alpha;
                return half4(body * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
