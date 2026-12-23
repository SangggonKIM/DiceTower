using UnityEngine;

namespace Game.Common
{
    // 화면 가운데 큰 글자 배너(LEGENDARY!, MILESTONE 등). 새 배너가 오면 이전 것을 바로 바꾼다.
    public interface IScreenBanner
    {
        void ShowBanner(string text, Color color);
    }
}
