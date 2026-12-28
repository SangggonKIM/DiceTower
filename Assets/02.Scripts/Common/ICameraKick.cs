namespace Game.Common
{
    // 화면 흔들림(IGameFeel)에 얹는 카메라 줌과 기울기. UI 캔버스는 카메라를 따라가서 월드만 움직여 보인다.
    public interface ICameraKick
    {
        // zoom: 0.05면 순간 5% 당겼다가 돌아온다. 겹치면 큰 값을 쓴다.
        void Kick(float zoom, float rollDegrees);

        // 다음에 바꿀 때까지 이 배율을 유지한다. 1이 원래 화면이다.
        void HoldZoom(float zoom, float seconds);
    }
}
