using UnityEngine;

namespace Game.Effects
{
    // 폭죽 한 종류의 동작 시트. 그림은 Tools/Art/fireworks.mjs가 만든다.
    [CreateAssetMenu(menuName = "DiceTower/Effects/Firework Style", fileName = "firework_style")]
    public sealed class FireworkStyleData : ScriptableObject
    {
        [SerializeField] private Sprite[] _frames;
        [SerializeField, Min(1f)] private float _framesPerSecond = 15f;

        public int FrameCount
        {
            get { return _frames.Length; }
        }

        public float Seconds
        {
            get { return _frames.Length / _framesPerSecond; }
        }

        public Sprite GetFrame(int frameIndex)
        {
            return _frames[Mathf.Clamp(frameIndex, 0, _frames.Length - 1)];
        }
    }
}
