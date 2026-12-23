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
    }
}
