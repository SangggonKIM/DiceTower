Shader "DiceTower/Text/NeonGlow"
{
    Properties
    {
        _MainTex ("Font Atlas", 2D) = "white" {}
        _FaceColor ("Face Color", Color) = (1, 1, 1, 1)
        [Header(Neon Glow)]
        _FaceWhiten ("Face Whiten", Range(0, 1)) = 0.5
        _FaceTint ("Face Tint (alpha replaces the text color)", Color) = (1, 1, 1, 0)
        _FaceBoldness ("Face Boldness", Range(0, 0.25)) = 0.06
        _HaloColor ("Halo Color (alpha replaces the text color)", Color) = (1, 1, 1, 0)
        _HaloStrength ("Halo Strength", Range(0, 1)) = 0.9
        _HaloGain ("Halo Light Gain", Range(1, 6)) = 1
        _HaloFalloff ("Halo Falloff", Range(0.3, 4)) = 1.3
        _RimBrightness ("Rim Brightness", Range(0, 1)) = 0.35
        _HaloBreath ("Halo Breath", Range(0, 1)) = 0
        _HaloBreathSeconds ("Halo Breath Seconds", Float) = 2.2
        [Header(CRT)]
        _ScanlineStrength ("Scanline Strength", Range(0, 1)) = 0
        _ScanlineSpacing ("Scanline Spacing (canvas units)", Float) = 6
        _ColorSplit ("Color Split (screen pixels)", Range(0, 4)) = 0
        _Flicker ("Flicker", Range(0, 0.5)) = 0
        [Header(Prism and Sheen)]
        _Prism ("Prism (replaces the text color)", Range(0, 1)) = 0
        _PrismSpeed ("Prism Speed", Float) = 0.25
        _PrismLength ("Prism Length (canvas units)", Float) = 160
        _SheenStrength ("Sheen Strength", Range(0, 1)) = 0
        _SheenSeconds ("Sheen Seconds", Float) = 2.5
        _SheenLength ("Sheen Gap (canvas units)", Float) = 420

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
            #include "PrismColor.hlsl"

            static const float PrismSteps = 14;
            static const float SheenWidth = 14;

            // 아틀라스 글자 여백의 끝에서도 거리값이 0이 아니라서, 이 값 밑은 버려야 글자 칸의 네모가 비치지 않는다.
            static const half AtlasPaddingValue = 0.1;

            sampler2D _MainTex;
            half4 _FaceColor;
            half _FaceWhiten;
            half4 _FaceTint;
            half _HaloGain;
            half _FaceBoldness;
            half4 _HaloColor;
            half _HaloStrength;
            half _HaloFalloff;
            half _RimBrightness;
            half _HaloBreath;
            float _HaloBreathSeconds;
            half _ScanlineStrength;
            float _ScanlineSpacing;
            half _ColorSplit;
            half _Flicker;
            half _Prism;
            float _PrismSpeed;
            float _PrismLength;
            half _SheenStrength;
            float _SheenSeconds;
            float _SheenLength;
            int _UIVertexColorAlwaysGammaSpace;

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 place : TEXCOORD1;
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
                output.place = vertex.xy;
                return output;
            }

            // 가로줄, 천천히 내려오는 밝은 띠, 잔떨림을 합친 브라운관 밝기.
            half crtBrightness(float height)
            {
                half darkLine = step(0.5, frac(height / _ScanlineSpacing));
                half band = pow(0.5 + 0.5 * cos((height / (_ScanlineSpacing * 12) + _Time.y * 0.45) * 6.2832), 8);
                half tremble = sin(_Time.y * 47) * sin(_Time.y * 13.7);
                return 1 - _ScanlineStrength * darkLine + _Flicker * (band * 2 + tremble);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float distanceValue = tex2D(_MainTex, input.uv).a;
                float edge = 0.5 - _FaceBoldness;
                float2 split = ddx(input.uv) * _ColorSplit;
                float3 splitDistances = float3(tex2D(_MainTex, input.uv + split).a, distanceValue, tex2D(_MainTex, input.uv - split).a);
                half3 face = saturate((splitDistances - edge) / max(fwidth(distanceValue), 0.0001) + 0.5);
                half nearness = saturate((distanceValue - AtlasPaddingValue) / (edge - AtlasPaddingValue));

                float slant = input.place.x + input.place.y * 0.6;
                half3 prismColor = PrismColor(floor(slant / _PrismLength * PrismSteps) / PrismSteps - _Time.y * _PrismSpeed);
                half3 textColor = lerp(input.color.rgb, prismColor, _Prism);
                half sheen = step(frac(slant / _SheenLength - _Time.y / _SheenSeconds) * _SheenLength, SheenWidth) * _SheenStrength;

                half breath = 1 - _HaloBreath * (0.5 + 0.5 * sin(_Time.y / _HaloBreathSeconds * 6.2832));
                half halo = pow(nearness, _HaloFalloff) * _HaloStrength * breath;
                // 글자 면과 똑같이 밝으면 글자가 묻혀서, 무지개 빛은 제곱해 짙게 깐다.
                half3 haloSource = lerp(input.color.rgb, prismColor * prismColor, _Prism);
                half3 haloColor = lerp(haloSource, _HaloColor.rgb, _HaloColor.a) * _HaloGain;
                // 글자 바로 옆만 어둡게 눌러 밝은 주사위 위에서도 글자가 읽힌다.
                haloColor *= lerp(1, _RimBrightness, smoothstep(0.45, 1, nearness));
                half3 faceColor = lerp(lerp(textColor, 1, _FaceWhiten), _FaceTint.rgb, _FaceTint.a);
                faceColor = lerp(faceColor, 1, sheen);
                haloColor *= 1 + sheen;

                half3 lit = lerp(haloColor * halo, faceColor, face) * crtBrightness(input.place.y);
                return half4(lit, lerp(halo, 1, max(face.r, max(face.g, face.b)))) * input.color.a;
            }
            ENDHLSL
        }
    }
}
