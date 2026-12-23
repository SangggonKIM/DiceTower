using System;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    [Serializable]
    public sealed class RarityReveal
    {
        [SerializeField] private string _rarity;
        [SerializeField] private FeelPulse _pulse;
        [SerializeField] private bool _showsDiceName;
        [SerializeField] private string _bannerText;
        [Tooltip("비워 두면 소리를 내지 않는다.")]
        [SerializeField] private SfxData _sfx;
        [Tooltip("소리의 타격과 같은 프레임에 빛이 주사위 면을 훑고 지나간다.")]
        [SerializeField] private bool _hasLightSweep;

        public RarityReveal(string rarity, FeelPulse pulse, bool showsDiceName, string bannerText)
        {
            _rarity = rarity;
            _pulse = pulse;
            _showsDiceName = showsDiceName;
            _bannerText = bannerText;
        }

        public string Rarity
        {
            get { return _rarity; }
        }

        public FeelPulse Pulse
        {
            get { return _pulse; }
        }

        public bool ShowsDiceName
        {
            get { return _showsDiceName; }
        }

        public bool HasBanner
        {
            get { return !string.IsNullOrEmpty(_bannerText); }
        }

        public string BannerText
        {
            get { return _bannerText; }
        }

        public bool HasLightSweep
        {
            get { return _hasLightSweep; }
        }

        public SfxData Sfx
        {
            get { return _sfx; }
        }
    }
}
