Shader "DiceTower/Text/NeonGlow"
{
    Properties
    {
        _MainTex ("Font Atlas", 2D) = "white" {}
        _FaceColor ("Face Color", Color) = (1, 1, 1, 1)
        [Header(Neon Glow)]
        _FaceWhiten ("Face Whiten", Range(0, 1)) = 0.5
        _FaceBoldness ("Face Boldness", Range(0, 0.25)) = 0.06
        _HaloColor ("Halo Color (alpha replaces the text color)", Color) = (1, 1, 1, 0)
        _HaloStrength ("Halo Strength", Range(0, 1)) = 0.9
        _HaloFalloff ("Halo Falloff", Range(0.3, 4)) = 1.3
        _RimBrightness ("Rim Brightness", Range(0, 1)) = 0.35

        // TextMeshPro가 이름으로 찾는 값. 아틀라스 여백을 끝까지 써야 글로우가 잘리지 않아서 _OutlineWidth를 1로 둔다.
        [HideInInspector] _FaceDilate ("Face Dilate", Range(-1, 1)) = 0
        [HideInInspector] _OutlineWidth ("Outline Thickness", Range(0, 1)) = 1
        [HideInInspector] _OutlineSoftness ("Outline Softness", Range(0, 1)) = 0
        [HideInInspector] _WeightNormal ("Weight Normal", Float) = 0
        [HideInInspector] _WeightBold ("Weight Bold", Float) = 0.5
        [HideInInspector] _ScaleRatioA ("Scale RatioA", Float) = 1
        [HideInInspector] _ScaleRatioB ("Scale RatioB", Float) = 1
        [HideInInspector] _ScaleRatioC ("Scale RatioC", Float) = 1
        [HideInInspector] _TextureWidth ("Texture Width", Float) = 512
        [HideInInspector] _TextureHeight ("Texture Height", Float) = 512
        [HideInInspector] _GradientScale ("Gradient Scale", Float) = 5
        [HideInInspector] _ScaleX ("Scale X", Float) = 1
        [HideInInspector] _ScaleY ("Scale Y", Float) = 1
        [HideInInspector] _Sharpness ("Sharpness", Range(-1, 1)) = 0
        [HideInInspector] _PerspectiveFilter ("Perspective Correction", Range(0, 1)) = 0.875
        [HideInInspector] _ClipRect ("Clip Rect", Vector) = (-32767, -32767, 32767, 32767)
        [HideInInspector] _MaskSoftnessX ("Mask SoftnessX", Float) = 0
        [HideInInspector] _MaskSoftnessY ("Mask SoftnessY", Float) = 0
        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _CullMode ("Cull Mode", Float) = 0
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull [_CullMode]
        ZWrite Off
        Lighting Off
        Fog { Mode Off }
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            // 아틀라스 글자 여백의 끝에서도 거리값이 0이 아니라서, 이 값 밑은 버려야 글자 칸의 네모가 비치지 않는다.
            static const half AtlasPaddingValue = 0.1;

            sampler2D _MainTex;
            half4 _FaceColor;
            half _FaceWhiten;
            half _FaceBoldness;
            half4 _HaloColor;
            half _HaloStrength;
            half _HaloFalloff;
            half _RimBrightness;
            int _UIVertexColorAlwaysGammaSpace;

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(float4 vertex : POSITION, float4 color : COLOR, float4 uv : TEXCOORD0)
            {
                if (_UIVertexColorAlwaysGammaSpace && !IsGammaSpace())
                {
                    color.rgb = UIGammaToLinear(color.rgb);
                }

                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.color = color * _FaceColor;
                output.uv = uv.xy;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float distanceValue = tex2D(_MainTex, input.uv).a;
                float edge = 0.5 - _FaceBoldness;
                half face = saturate((distanceValue - edge) / max(fwidth(distanceValue), 0.0001) + 0.5);
                half nearness = saturate((distanceValue - AtlasPaddingValue) / (edge - AtlasPaddingValue));

                half halo = pow(nearness, _HaloFalloff) * _HaloStrength;
                half3 haloColor = lerp(input.color.rgb, _HaloColor.rgb, _HaloColor.a);
                // 글자 바로 옆만 어둡게 눌러 밝은 주사위 위에서도 글자가 읽힌다.
                haloColor *= lerp(1, _RimBrightness, smoothstep(0.45, 1, nearness));
                half3 faceColor = lerp(input.color.rgb, 1, _FaceWhiten);

                half4 glowing = half4(haloColor * halo, halo);
                return lerp(glowing, half4(faceColor, 1), face) * input.color.a;
            }
            ENDHLSL
        }
    }
}
