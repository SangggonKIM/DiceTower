#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#else
using UnityEngine;
#endif

namespace Game.Outgame.Auth
{
    // WebGL의 PlayerPrefs는 페이지 주소마다 따로 저장되는데 itch.io는 빌드를 올릴 때마다 주소가 바뀐다.
    // 업데이트 뒤에도 같은 게스트로 들어오도록 도메인 단위인 localStorage에 직접 둔다.
    public sealed class BrowserGuestIdRepository : IGuestIdRepository
    {
        private const string GuestIdKey = "DiceTower_GuestId";

#if UNITY_WEBGL && !UNITY_EDITOR
        public string LoadGuestId()
        {
            return ReadLocalStorage(GuestIdKey);
        }

        public void SaveGuestId(string guestId)
        {
            WriteLocalStorage(GuestIdKey, guestId);
        }

        [DllImport("__Internal")]
        private static extern string ReadLocalStorage(string key);

        [DllImport("__Internal")]
        private static extern void WriteLocalStorage(string key, string value);
#else
        public string LoadGuestId()
        {
            return PlayerPrefs.GetString(GuestIdKey, string.Empty);
        }

        public void SaveGuestId(string guestId)
        {
            PlayerPrefs.SetString(GuestIdKey, guestId);
            PlayerPrefs.Save();
        }
#endif
    }
}
