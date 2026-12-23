#if !UNITY_WEBGL || UNITY_EDITOR
using UnityEngine;

namespace Game.Effects
{
    public sealed class AudioFilterBgmLowPass : IBgmLowPass
    {
        private readonly AudioLowPassFilter[] _filters;

        public AudioFilterBgmLowPass(AudioSource[] bgmSources)
        {
            _filters = new AudioLowPassFilter[bgmSources.Length];
            for (int i = 0; i < bgmSources.Length; i++)
            {
                _filters[i] = bgmSources[i].gameObject.AddComponent<AudioLowPassFilter>();
                _filters[i].enabled = false;
            }
        }

        public void SetCutoff(float cutoffHz)
        {
            foreach (AudioLowPassFilter filter in _filters)
            {
                filter.cutoffFrequency = cutoffHz;
                filter.enabled = cutoffHz < BgmMuffler.OpenCutoffHz;
            }
        }
    }
}
#endif
