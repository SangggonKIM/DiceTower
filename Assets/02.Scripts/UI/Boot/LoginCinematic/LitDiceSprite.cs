using System;
using UnityEngine;

namespace Game.UI
{
    [Serializable]
    public struct LitDiceSprite
    {
        [SerializeField] private Sprite _body;
        [SerializeField] private Sprite _glow;

        public Sprite Body
        {
            get { return _body; }
        }

        public Sprite Glow
        {
            get { return _glow; }
        }
    }
}
