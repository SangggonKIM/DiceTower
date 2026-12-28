Shader "DiceTower/UI/AugmentCard"
{
    Properties
    {
        [PerRendererData] _MainTex ("Card", 2D) = "white" {}
        [Header(Shine)]
        _Shine ("Shine (0 to 1 crosses the card once)", Range(0, 1)) = 0
        _ShineColor ("Shine Color", Color) = (1, 0.96, 0.84, 1)
        _ShineStrength ("Shine Strength", Range(0, 1)) = 0.55
        _ShineWidth ("Shine Width (card pixels)", Range(2, 60)) = 16
        _ShineSlope ("Shine Slope", Range(0, 1.5)) = 0.45
        [Header(Rim)]
        _Rim ("Rim (0 to 1, selected card)", Range(0, 1)) = 0
        _RimColor ("Rim Color", Color) = (1, 0.74, 0.22, 1)
        _RimWidth ("Rim Width (card pixels)", Range(1, 8)) = 4
        _HaloWidth ("Halo Width (card pixels, up to the mesh margin)", Range(1, 8)) = 7
        _HaloStrength ("Halo Strength", Range(0, 1)) = 0.6
        [Header(Flash)]
        _Flash ("Flash (0 to 1)", Range(0, 1)) = 0
        _FlashColor ("Flash Color", Color) = (1, 0.97, 0.88, 1)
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

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _Shine;
            half4 _ShineColor;
            half _ShineStrength;
            float _ShineWidth;
            float _ShineSlope;
            half _Rim;
            half4 _RimColor;
            float _RimWidth;
            float _HaloWidth;
            half _HaloStrength;
            half _Flash;
            half4 _FlashColor;

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                nointerpolation float4 frame : TEXCOORD1;
            };

            Varyings vert(float4 vertex : POSITION, half4 color : COLOR, float2 uv : TEXCOORD0, float4 frame : TEXCOORD1)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.color = color;
                output.uv = uv;
                output.frame = frame;
                return output;
            }

            // frame: 시트에서 지금 그릴 칸(uv). 칸 밖은 비워서 옆 칸이 새어 나오지 않게 한다.
            half4 PixelAt(float2 pixel, float4 frame)
            {
                float2 uv = (pixel + 0.5) * _MainTex_TexelSize.xy;
                half isInside = step(frame.x, uv.x) * step(uv.x, frame.z) * step(frame.y, uv.y) * step(uv.y, frame.w);
                half4 color = tex2Dlod(_MainTex, float4(uv, 0, 0));
                return half4(color.rgb * color.a, color.a) * isInside;
            }

            // 점 필터 그림을 기울이거나 정수배가 아닌 크기로 그리면 픽셀이 자글거려서, 픽셀 경계만 화면 1픽셀만큼 섞는다.
            half4 SmoothPixel(float2 uv, float4 frame)
            {
                float2 position = uv * _MainTex_TexelSize.zw - 0.5;
                float2 pixel = floor(position);
                float2 blend = saturate((position - pixel - 0.5) / max(fwidth(position), 0.0001) + 0.5);
                half4 low = lerp(PixelAt(pixel, frame), PixelAt(pixel + float2(1, 0), frame), blend.x);
                half4 high = lerp(PixelAt(pixel + float2(0, 1), frame), PixelAt(pixel + float2(1, 1), frame), blend.x);
                return lerp(low, high, blend.y);
            }

            half ShineAt(float2 pixel, float2 size)
            {
                float slant = pixel.x + pixel.y * _ShineSlope;
                float reach = size.x + size.y * _ShineSlope;
                float center = lerp(-_ShineWidth, reach + _ShineWidth, _Shine);
                return step(abs(slant - center), _ShineWidth * 0.5) * 0.6
                    + step(abs(slant - center), _ShineWidth * 0.2) * 0.4;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 size = (input.frame.zw - input.frame.xy) * _MainTex_TexelSize.zw;
                float2 pixel = floor((input.uv - input.frame.xy) * _MainTex_TexelSize.zw) + 0.5;
                float2 fromEdge = abs(pixel - size * 0.5) - size * 0.5;
                half isRim = step(-_RimWidth, max(fromEdge.x, fromEdge.y)) * _Rim;
                half halo = saturate(1 - length(max(fromEdge, 0)) / _HaloWidth);

                half4 card = SmoothPixel(input.uv, input.frame);
                half brightness = dot(card.rgb, half3(0.3, 0.59, 0.11));
                card.rgb = lerp(card.rgb, _RimColor.rgb * (brightness + 0.15 * card.a), isRim);
                card.rgb = lerp(card.rgb, _ShineColor.rgb * card.a, ShineAt(pixel, size) * _ShineStrength);
                card.rgb = lerp(card.rgb, _FlashColor.rgb * card.a, _Flash);
                card.rgb *= input.color.rgb;
                card.rgb += _RimColor.rgb * halo * halo * _HaloStrength * max(_Rim, _Flash) * (1 - card.a);
                return card * input.color.a;
            }
            ENDHLSL
        }
    }
}
