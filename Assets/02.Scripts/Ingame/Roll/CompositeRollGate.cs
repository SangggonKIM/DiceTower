using System.Collections.Generic;

namespace Game.Ingame
{
    // 굴림을 막는 화면이 여러 개일 때 하나라도 막으면 막는다.
    public sealed class CompositeRollGate : IRollGate
    {
        private readonly IReadOnlyList<IRollGate> _gates;

        public CompositeRollGate(IReadOnlyList<IRollGate> gates)
        {
            _gates = gates;
        }

        public bool IsRollBlocked
        {
            get
            {
                foreach (IRollGate gate in _gates)
                {
                    if (gate.IsRollBlocked)
                    {
                        return true;
                    }
                }

                return false;
            }
        }
    }
}
