#ifndef DICETOWER_PRISM_COLOR
#define DICETOWER_PRISM_COLOR

// 흰빛 사이로 하늘·보라·분홍·금빛이 지나가는 무지개. Linear 색 공간이라 화면에는 이 값보다 밝게 나온다.
half3 PrismColor(float phase)
{
    half3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (phase + float3(0.0, 0.67, 0.36)));
    half whiteness = 0.5 + 0.5 * sin(6.2831853 * phase * 2.3);
    return lerp(half3(0.18, 0.12, 0.5) + rainbow * half3(0.82, 0.62, 0.5), half3(1, 0.98, 1), whiteness * 0.3);
}

#endif
