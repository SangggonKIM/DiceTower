#if !UNITY_WEBGL || UNITY_EDITOR
namespace Game.Effects
{
    // AudioSource는 루프 지점을 정할 수 없어서 클립 전체를 돈다. 겹친 길이만큼(0.02초) 한 번 더 들릴 뿐이라 에디터 확인용으로 충분하다.
    public sealed class WholeClipBgmLoopPoint : IBgmLoopPoint
    {
        public void SetLoopOverlap(float overlapSeconds)
        {
        }
    }
}
#endif
