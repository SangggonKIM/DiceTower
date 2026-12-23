using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    public sealed class BeamSpawner : MonoBehaviour, IBeamSpawner
    {
        [SerializeField] private LightBeam _beamPrefab;
        [SerializeField] private Transform _beamRoot;

        private ComponentPool<LightBeam> _beamPool;

        public void ShowBeam(Vector2 bottomPosition, float width, float height, Color color)
        {
            _beamPool ??= new ComponentPool<LightBeam>(_beamPrefab, _beamRoot);
            _beamPool.Rent().Play(bottomPosition, width, height, color, _beamPool.Return);
        }
    }
}
