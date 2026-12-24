Shader "DiceTower/UI/WhiskyLiquor"
{
    // 좌표는 술잔 그림의 픽셀(왼쪽 아래가 0). 잔 모양 값은 GlassShape가 읽어 얼음 위치에도 쓴다.
    Properties
    {
        [PerRendererData] _MainTex ("Unused", 2D) = "white" {}
        _CenterX ("Center X", Float) = 56
        _FloorY ("Floor Y", Float) = 13
        _BrimY ("Brim Y (full)", Float) = 62
        _FloorHalf ("Half Width At Floor", Float) = 38
        _BrimHalf ("Half Width At Brim", Float) = 48
        _Squash ("Ellipse Squash", Range(0, 0.5)) = 0.13
        _RippleWaves ("Ripple Waves", Float) = 0.16
        _DeepColor ("Deep", Color) = (0.318, 0.078, 0.098, 1)
        _RedColor ("Red", Color) = (0.549, 0.157, 0.09, 1)
        _AmberColor ("Amber", Color) = (0.82, 0.38, 0.08, 1)
        _GoldColor ("Gold", Color) = (0.95, 0.66, 0.2, 1)
        _BoneColor ("Bone", Color) = (0.94, 0.9, 0.796, 1)
        _BodyOpacity ("Body Opacity", Range(0, 1)) = 0.92
        _CoverOpacity ("Cover Opacity (over ice)", Range(0, 1)) = 0.42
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

            float _CenterX;
            float _FloorY;
            float _BrimY;
            float _FloorHalf;
            float _BrimHalf;
            float _Squash;
            float _RippleWaves;
            half4 _DeepColor;
            half4 _RedColor;
            half4 _AmberColor;
            half4 _GoldColor;
            half4 _BoneColor;
            float _BodyOpacity;
            float _CoverOpacity;

            struct Attributes
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float4 art : TEXCOORD0;
                float4 pose : TEXCOORD1;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float4 art : TEXCOORD0;
                float4 pose : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                output.art = input.art;
                output.pose = input.pose;
                return output;
            }

            float HalfWidthAt(float y)
            {
                return lerp(_FloorHalf, _BrimHalf, (y - _FloorY) / (_BrimY - _FloorY));
            }

            float ArcAt(float fromCenter, float halfWidth)
            {
                float ratio = fromCenter / halfWidth;
                return halfWidth * _Squash * sqrt(saturate(1 - ratio * ratio));
            }

            float Hash(float value)
            {
                return frac(sin(value * 127.1) * 43758.5453);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 pixel = floor(input.art.xy) + 0.5;
                float isCover = input.art.z;
                float flash = input.art.w;
                float phase = input.pose.w;
                float fromCenter = pixel.x - _CenterX;

                float surface = input.pose.x + input.pose.y * fromCenter + input.pose.z * sin(fromCenter * _RippleWaves + phase);
                clip(input.pose.x - _FloorY - 0.4);
                surface = max(surface, _FloorY);
                float surfaceHalf = HalfWidthAt(surface);
                float frontLine = surface - ArcAt(fromCenter, surfaceHalf);
                float backLine = surface + ArcAt(fromCenter, surfaceHalf);
                float floorLine = _FloorY - ArcAt(fromCenter, _FloorHalf);
                float bodyHalf = HalfWidthAt(pixel.y);

                bool isTop = pixel.y > frontLine && pixel.y <= backLine && abs(fromCenter) < surfaceHalf;
                bool isBody = pixel.y <= frontLine && pixel.y >= floorLine && abs(fromCenter) < bodyHalf;
                clip((isTop && isCover < 0.5) || isBody ? 1 : -1);

                // 흔들리는 빛 줄기와 가장자리 그늘을 몇 단계로 끊어 도트 느낌을 낸다.
                float sway = floor(phase * 3) / 3;
                float streak = sin(fromCenter * 0.34 + sin(pixel.y * 0.17 + sway) * 1.6 + sway * 0.5) * sin(fromCenter * 0.13 - sway * 0.4 + 1.3);
                float side = abs(fromCenter) / max(bodyHalf, 1);
                float depth = saturate((frontLine - pixel.y) / 34);
                float light = 0.62 + streak * 0.3 - depth * 0.34 - side * side * side * 0.45;
                // 바닥에 고인 금빛
                light += saturate(1 - (pixel.y - floorLine) / 7) * (1 - side) * 0.45;

                half3 color = light > 0.74 ? _GoldColor.rgb : light > 0.46 ? _AmberColor.rgb : light > 0.2 ? _RedColor.rgb : _DeepColor.rgb;
                float alpha = lerp(_BodyOpacity, _CoverOpacity, isCover);

                if (isTop)
                {
                    float across = (pixel.y - frontLine) / max(backLine - frontLine, 1);
                    float glint = sin(fromCenter * 0.22 - sway * 1.2 + across * 2) + across * 0.6;
                    color = glint > 1.05 ? _GoldColor.rgb : glint > -0.2 ? lerp(_AmberColor.rgb, _GoldColor.rgb, 0.45) : _AmberColor.rgb;
                    if (backLine - pixel.y < 1)
                    {
                        color = _RedColor.rgb;
                    }
                }
                else if (frontLine - pixel.y < 1)
                {
                    color = _BoneColor.rgb;
                    alpha = 0.95;
                }
                else if (frontLine - pixel.y < 2)
                {
                    color = _GoldColor.rgb;
                    alpha = max(alpha, 0.7);
                }
                else
                {
                    float column = floor(pixel.x / 7);
                    float bubble = lerp(floorLine, frontLine, frac(phase * (0.05 + Hash(column) * 0.06) + Hash(column + 9)));
                    bool isBubble = Hash(column + 31) > 0.45 && floor(pixel.x) == column * 7 + floor(Hash(column + 5) * 6) && abs(pixel.y - bubble) < 0.6;
                    color = isBubble ? _BoneColor.rgb : color;
                }

                color = lerp(color, _BoneColor.rgb, flash * 0.75);
                return half4(color, saturate(alpha + flash * 0.3) * input.color.a);
            }
            ENDHLSL
        }
    }
}
