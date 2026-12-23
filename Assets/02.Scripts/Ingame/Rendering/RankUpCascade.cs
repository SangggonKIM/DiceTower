using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    // 승급한 주사위를 한 단계씩 간격을 두고 보여 준다. 단계마다 소리의 음이 올라간다.
    // 소리 길이는 배속(SPEED)을 따르지 않으므로 간격도 실제 시간으로 잰다.
    public sealed class RankUpCascade
    {
        private readonly RankUpTimings _timings;
        private readonly ISfxPlayer _sfxPlayer;
        private readonly SfxData _rankUpSfx;
        private readonly Action<IReadOnlyList<int>> _showBeams;
        private readonly Action<int> _changeLook;

        private readonly List<int> _addedDice = new List<int>();
        private readonly List<RankUpStep> _unfinishedSteps = new List<RankUpStep>();
        private readonly List<Sequence> _sequences = new List<Sequence>();
        private float _nextBeamTime;
        private int _pitchStep;

        public RankUpCascade(
            RankUpTimings timings,
            ISfxPlayer sfxPlayer,
            SfxData rankUpSfx,
            Action<IReadOnlyList<int>> showBeams,
            Action<int> changeLook)
        {
            _timings = timings;
            _sfxPlayer = sfxPlayer;
            _rankUpSfx = rankUpSfx;
            _showBeams = showBeams;
            _changeLook = changeLook;
        }

        private float MaxCascadeSeconds
        {
            get { return _timings.MaxSteps * _timings.StepSeconds; }
        }

        public void Add(int dieIndex)
        {
            _addedDice.Add(dieIndex);
        }

        // 같은 프레임에 승급한 주사위를 모아 한 번에 단계로 나눈다.
        public void StartAdded()
        {
            if (_addedDice.Count == 0)
            {
                return;
            }

            // 승급 버튼을 연타해서 밀린 연출이 길어지면 앞의 것은 소리 없이 마무리한다.
            if (_nextBeamTime - Time.unscaledTime > MaxCascadeSeconds)
            {
                FinishAll();
            }

            if (_unfinishedSteps.Count == 0)
            {
                _pitchStep = 0;
            }

            float soundLeadSeconds = SfxData.HitSecondsOf(_rankUpSfx);
            float firstBeamDelay = Mathf.Max(soundLeadSeconds, _nextBeamTime - Time.unscaledTime);
            int stepCount = Mathf.Min(_addedDice.Count, _timings.MaxSteps);
            Sequence sequence = DOTween.Sequence().SetUpdate(true);
            for (int stepIndex = 0; stepIndex < stepCount; stepIndex++)
            {
                InsertStep(sequence, firstBeamDelay + (stepIndex * _timings.StepSeconds), CreateStep(stepIndex, stepCount));
            }

            _nextBeamTime = Time.unscaledTime + firstBeamDelay + (stepCount * _timings.StepSeconds);
            _sequences.Add(sequence);
            _addedDice.Clear();
        }

        // 남은 단계를 소리 없이 한꺼번에 보여 준다.
        public void FinishAll()
        {
            CancelScheduled();
            foreach (RankUpStep step in _unfinishedSteps)
            {
                if (!step.IsBeamShown)
                {
                    _showBeams(step.DieIndices);
                }

                ChangeLooks(step);
            }

            _unfinishedSteps.Clear();
            _nextBeamTime = 0f;
        }

        public void CancelScheduled()
        {
            foreach (Sequence sequence in _sequences)
            {
                sequence.Kill();
            }

            _sequences.Clear();
        }

        private RankUpStep CreateStep(int stepIndex, int stepCount)
        {
            int firstOrder = stepIndex * _addedDice.Count / stepCount;
            int endOrder = (stepIndex + 1) * _addedDice.Count / stepCount;
            var step = new RankUpStep(_addedDice.GetRange(firstOrder, endOrder - firstOrder));
            _unfinishedSteps.Add(step);
            return step;
        }

        private void InsertStep(Sequence sequence, float beamTime, RankUpStep step)
        {
            SfxShape shape = _timings.ShapeAtStep(_pitchStep);
            float lookChangeDelay = (_timings.LookChangeSeconds - SfxData.HitSecondsOf(_rankUpSfx)) / shape.PitchScale;
            sequence.InsertSfx(beamTime, _sfxPlayer, _rankUpSfx, shape);
            sequence.InsertCallback(beamTime, () => ShowBeams(step));
            sequence.InsertCallback(beamTime + lookChangeDelay, () => FinishStep(step));
            _pitchStep++;
        }

        private void ShowBeams(RankUpStep step)
        {
            step.IsBeamShown = true;
            _showBeams(step.DieIndices);
        }

        private void FinishStep(RankUpStep step)
        {
            ChangeLooks(step);
            _unfinishedSteps.Remove(step);
            if (_unfinishedSteps.Count == 0)
            {
                _sequences.Clear();
            }
        }

        private void ChangeLooks(RankUpStep step)
        {
            foreach (int dieIndex in step.DieIndices)
            {
                _changeLook(dieIndex);
            }
        }

        private sealed class RankUpStep
        {
            public RankUpStep(IReadOnlyList<int> dieIndices)
            {
                DieIndices = dieIndices;
            }

            public IReadOnlyList<int> DieIndices { get; }

            public bool IsBeamShown { get; set; }
        }
    }
}
