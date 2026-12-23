using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    // 기획서 19-5절 도감 완성 축하(배너 + 폭죽 3발)를 기록 목표 돌파에도 같이 쓴다.
    public sealed class BannerFireworkCelebration : MonoBehaviour, ICelebration
    {
        private const float FireworkStartViewportY = 0.05f;
        private const float FireworkApexViewportY = 0.65f;
        private const int FireworkBurstCount = 2;

        private static readonly float[] FireworkViewportXs = { 0.3f, 0.5f, 0.7f };

        [SerializeField] private Color[] _fireworkColors = { new Color(1f, 0.84f, 0.2f), new Color(1f, 0.17f, 0.84f), new Color(0f, 0.94f, 1f) };

        private IScreenBanner _screenBanner;
        private IFireworkLauncher _fireworkLauncher;
        private Camera _worldCamera;

        public void Construct(IScreenBanner screenBanner, IFireworkLauncher fireworkLauncher, Camera worldCamera)
        {
            _screenBanner = screenBanner;
            _fireworkLauncher = fireworkLauncher;
            _worldCamera = worldCamera;
        }

        public void Celebrate(string bannerText, Color bannerColor)
        {
            _screenBanner.ShowBanner(bannerText, bannerColor);
            for (int fireworkIndex = 0; fireworkIndex < FireworkViewportXs.Length; fireworkIndex++)
            {
                float viewportX = FireworkViewportXs[fireworkIndex];
                Vector2 from = _worldCamera.ViewportToWorldPoint(new Vector3(viewportX, FireworkStartViewportY, 0f));
                Vector2 apex = _worldCamera.ViewportToWorldPoint(new Vector3(viewportX, FireworkApexViewportY, 0f));
                _fireworkLauncher.LaunchInTurn(from, apex, _fireworkColors[fireworkIndex % _fireworkColors.Length], FireworkBurstCount);
            }
        }
    }
}
