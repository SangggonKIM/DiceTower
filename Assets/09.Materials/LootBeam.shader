Shader "DiceTower/UI/LootBeam"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _MouthWidth ("Mouth Width (ratio)", Range(0, 1)) = 0.22
        _Grid ("Pixel Grid (x, y)", Vector) = (60, 300, 0, 0)
        _StreamCount ("Stream Stripes", Float) = 9
        _StreamSpeed ("Stream Speed", Float) = 3.2
        _StreamStrength ("Stream Strength", Range(0, 1)) = 0.3
        _CoreStrength ("Core Strength", Range(0, 1)) = 0.35
        _ScanStrength ("CRT Scanline Strength", Range(0, 1)) = 0.22
        _Fringe ("CRT Color Fringe Width", Range(0, 0.3)) = 0.09
        _EndFade ("End Fade", Range(0, 1)) = 0.35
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
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            float _MouthWidth;
            float4 _Grid;
            float _StreamCount;
            float _StreamSpeed;
            float _StreamStrength;
            float _CoreStrength;
            float _ScanStrength;
            float _Fringe;
            float _EndFade;
            float4 _ClipRect;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 canvasPosition : TEXCOORD1;
                half4 color : COLOR;
            };

            Varyings vert(float4 vertex : POSITION, float2 uv : TEXCOORD0, half4 color : COLOR)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.uv = uv;
                output.canvasPosition = vertex.xy;
                output.color = color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 cell = floor(input.uv * _Grid.xy);
                float2 uv = (cell + 0.5) / _Grid.xy;
                float halfWidth = 0.5 * lerp(_MouthWidth, 1, uv.y);
                float side = (uv.x - 0.5) / halfWidth;
                float inside = step(abs(side), 1);

                float stream = step(0.5, frac(uv.y * _StreamCount + abs(side) * 0.35 - _Time.y * _StreamSpeed));
                float core = floor(saturate(1 - abs(side)) * 4) / 4;
                half3 color = input.color.rgb * (1 + stream * _StreamStrength) + core * _CoreStrength * input.color.rgb;

                float fringe = step(1 - _Fringe / halfWidth * 0.5, abs(side));
                half3 fringeColor = side < 0 ? half3(1, 0.12, 0.08) : half3(0.1, 0.55, 0.75);
                color = lerp(color, fringeColor, fringe * 0.7);
                color *= 1 - _ScanStrength * step(2, fmod(cell.y, 3));

                float alpha = inside * input.color.a * (1 - _EndFade * floor(uv.y * 8) / 8);
                #ifdef UNITY_UI_CLIP_RECT
                alpha *= UnityGet2DClipping(input.canvasPosition, _ClipRect);
                #endif
                return half4(color * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
