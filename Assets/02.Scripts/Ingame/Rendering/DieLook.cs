using UnityEngine;

namespace Game.Ingame
{
    public readonly struct DieLook
    {
        public static readonly DieLook Plain = new DieLook(Color.white, false);

        public DieLook(Color tint, bool isPrismatic)
        {
            Tint = tint;
            IsPrismatic = isPrismatic;
        }

        public Color Tint { get; }

        public bool IsPrismatic { get; }
    }
}
