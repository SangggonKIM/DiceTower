Shader "DiceTower/PixelFirework"
{
    // 폭죽 시트(R 밝기, G 둘째 색이 섞이는 정도, A 투명도)에 색을 입힌다. 옅은 연무는 뒤를 가리지 않고 빛만 더한다.
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        [PerRendererData] _CoreColor ("Core Color", Color) = (1, 1, 1, 1)
        _DarkTail ("Dark Tail", Range(0, 1)) = 0.3
        _WhiteStart ("White Start", Range(0, 1)) = 0.7
        _Glow ("Glow", Range(1, 3)) = 1.25
        _ScanStrength ("Scanline Strength", Range(0, 0.5)) = 0.12
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "PreviewType" = "Plane" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend One OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            half4 _CoreColor;
            half _DarkTail;
            half _WhiteStart;
            half _Glow;
            half _ScanStrength;

            struct Attributes
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 screen : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.color = input.color;
                output.uv = input.uv;
                output.screen = ComputeScreenPos(output.position);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 data = tex2D(_MainTex, input.uv);
                half3 tint = lerp(input.color.rgb, _CoreColor.rgb, data.g);
                half3 burning = tint * lerp(_DarkTail, 1, saturate(data.r / _WhiteStart));
                half3 color = lerp(burning, half3(1, 1, 1), saturate((data.r - _WhiteStart) / (1 - _WhiteStart))) * _Glow;
                float scan = fmod(floor(input.screen.y / input.screen.w * 360), 2);
                color *= 1 - scan * _ScanStrength;
                half alpha = data.a * input.color.a;
                return half4(color * alpha, step(0.9, data.a) * alpha);
            }
            ENDHLSL
        }
    }
}
