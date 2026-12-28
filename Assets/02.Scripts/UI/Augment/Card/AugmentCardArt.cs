using System;
using UnityEngine;

namespace Game.UI
{
    // 증강 하나의 카드 그림과, 말풍선에서 색으로 강조할 단어.
    [Serializable]
    public sealed class AugmentCardArt
    {
        [Tooltip("AugmentTable의 Id.")]
        [SerializeField] private string _augmentId;
        [SerializeField] private Sprite _cardSprite;
        [Tooltip("되풀이해서 넘기는 그림. 첫 장은 Card Sprite와 같다. 비우면 멈춘 그림으로 보인다.")]
        [SerializeField] private Sprite[] _loopFrames = Array.Empty<Sprite>();
        [Tooltip("설명에서 이름 색으로 강조할 단어. 배수(x2)는 적지 않아도 강조된다.")]
        [SerializeField] private string[] _highlightWords = Array.Empty<string>();
        [SerializeField] private Color _nameColor = Color.white;

        public string AugmentId
        {
            get { return _augmentId; }
        }

        public Sprite CardSprite
        {
            get { return _cardSprite; }
        }

        public Sprite LoopFrameAt(float frame)
        {
            return _loopFrames.Length == 0 ? _cardSprite : _loopFrames[(int)frame % _loopFrames.Length];
        }

        public string[] HighlightWords
        {
            get { return _highlightWords; }
        }

        public Color NameColor
        {
            get { return _nameColor; }
        }
    }
}
