using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    // 4분짜리 곡은 풀면 100MB 가까이 되므로, 재생할 곡만 메모리에 올리고 끝나면 내린다.
    public static class BgmClipLoader
    {
        public static void Load(BgmData bgm)
        {
            LoadClip(bgm.IntroClip);
            LoadClip(bgm.Clip);
        }

        public static void Unload(BgmData bgm)
        {
            UnloadClip(bgm.IntroClip);
            UnloadClip(bgm.Clip);
        }

        public static bool IsLoading(BgmData bgm)
        {
            return IsLoading(bgm.IntroClip) || IsLoading(bgm.Clip);
        }

        private static bool IsLoading(AudioClip clip)
        {
            return clip != null && clip.loadState == AudioDataLoadState.Loading;
        }

        private static void LoadClip(AudioClip clip)
        {
            if (clip != null && clip.loadState == AudioDataLoadState.Unloaded)
            {
                clip.LoadAudioData();
            }
        }

        private static void UnloadClip(AudioClip clip)
        {
            if (clip != null)
            {
                clip.UnloadAudioData();
            }
        }
    }
}
