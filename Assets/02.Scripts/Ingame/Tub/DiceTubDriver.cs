using UnityEngine;

namespace Game.Ingame
{
    public sealed class DiceTubDriver : MonoBehaviour
    {
        private IRollTicker _rollTicker;
        private IDiceTubSimulation _simulation;

        public void Construct(IRollTicker rollTicker, IDiceTubSimulation simulation)
        {
            _rollTicker = rollTicker;
            _simulation = simulation;
        }

        private void Update()
        {
            if (_rollTicker == null)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            _rollTicker.Tick(deltaTime);
            _simulation.Step(deltaTime);
        }

        private void OnDestroy()
        {
            _rollTicker?.Dispose();
            _simulation?.Dispose();
        }
    }
}
