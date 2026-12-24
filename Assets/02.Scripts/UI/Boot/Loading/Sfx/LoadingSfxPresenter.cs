using System.Collections.Generic;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 로딩 화면 볼거리의 그림이 넘어가는 프레임에 그 장에 적힌 소리를 낸다. 끄면 이어지던 소리를 모두 줄여 멈춘다.
    public sealed class LoadingSfxPresenter : ViewBase
    {
        private const int FirstCharacter = 0;

        [SerializeField] private LoadingShowView _showView;
        [SerializeField] private TextSwayView _loadingText;
        [Tooltip("연출이 한 바퀴 돌아 되풀이될 때부터 모든 소리에 곱하는 볼륨.")]
        [SerializeField, Range(0f, 1f)] private float _repeatVolumeScale = 0.5f;
        [Tooltip("화면이 끊긴 사이 지나간 소리는 다시 보이는 첫 장에서 낸다. 이보다 많은 장이 지났으면 그 움직임은 이미 끝났으므로 내지 않는다.")]
        [SerializeField, Min(0)] private int _maxLateFrames = 6;
        [Tooltip("로딩이 도중에 끝날 때 이어지던 소리를 줄이는 시간.")]
        [SerializeField, Min(0f)] private float _cancelFadeSeconds = 0.1f;

        private readonly List<DueSfx> _dueSfx = new List<DueSfx>();
        private readonly Dictionary<FrameLoopSfxCue, SfxLoopHandle> _playingLoops = new Dictionary<FrameLoopSfxCue, SfxLoopHandle>();
        private ISfxPlayer _sfxPlayer;
        private ISfxLoopVoicePlayer _sfxLoopPlayer;
        private int _letterNote;
        private int _lastLetterNoteFrame;
        private int _startedWaveCount;

        public void Construct(ISfxPlayer sfxPlayer, ISfxLoopVoicePlayer sfxLoopPlayer)
        {
            _sfxPlayer = sfxPlayer;
            _sfxLoopPlayer = sfxLoopPlayer;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _showView.OnFramesPassed += PlayPassedFrames;
            _loadingText.OnCharacterRising += PlayLetterWave;
        }

        protected override void Unsubscribe()
        {
            _showView.OnFramesPassed -= PlayPassedFrames;
            _loadingText.OnCharacterRising -= PlayLetterWave;
            StopLoops();
        }

        private void PlayPassedFrames(LoadingShow show, int firstPassedFrame, int shownFrame)
        {
            for (int playedFrame = firstPassedFrame; playedFrame <= shownFrame; playedFrame++)
            {
                CollectDueSfx(show, playedFrame, shownFrame - playedFrame > _maxLateFrames);
            }

            foreach (DueSfx due in _dueSfx)
            {
                _sfxPlayer.PlaySfxFromHit(due.Sfx, due.Shape);
            }

            _dueSfx.Clear();
            UpdateLoops(show, shownFrame);
        }

        // 한꺼번에 지나간 장에 같은 소리가 여러 번 있으면 마지막 것만 남긴다.
        private void CollectDueSfx(LoadingShow show, int playedFrame, bool isTooLate)
        {
            int frameIndex = show.FrameIndexAt(playedFrame);
            foreach (FrameSfxCue cue in show.Sfx.Cues)
            {
                int note = cue.NoteAt(frameIndex);
                if (note == FrameSfxCue.NoNote)
                {
                    continue;
                }

                _dueSfx.RemoveAll(due => due.Sfx == cue.Sfx || due.Sfx == cue.CutSfx);
                if (cue.CutSfx != null)
                {
                    _sfxPlayer.StopSfx(cue.CutSfx);
                }

                if (!isTooLate)
                {
                    _dueSfx.Add(new DueSfx(cue.Sfx, cue.ShapeAt(note).ScaleVolume(VolumeScaleAt(show, playedFrame))));
                }
            }
        }

        private void UpdateLoops(LoadingShow show, int shownFrame)
        {
            int frameIndex = show.FrameIndexAt(shownFrame);
            foreach (FrameLoopSfxCue cue in show.Sfx.Loops)
            {
                bool isPlaying = _playingLoops.TryGetValue(cue, out SfxLoopHandle loop);
                if (!cue.IsSoundingAt(frameIndex))
                {
                    if (isPlaying)
                    {
                        _sfxLoopPlayer.StopSfxLoop(loop, cue.StopFadeSeconds);
                        _playingLoops.Remove(cue);
                    }

                    continue;
                }

                SfxShape shape = cue.ShapeAt(frameIndex).ScaleVolume(VolumeScaleAt(show, shownFrame));
                if (isPlaying)
                {
                    _sfxLoopPlayer.ShapeSfxLoop(loop, shape);
                }
                else
                {
                    _playingLoops.Add(cue, _sfxLoopPlayer.StartSfxLoop(cue.Sfx, shape));
                }
            }
        }

        private void StopLoops()
        {
            foreach (SfxLoopHandle loop in _playingLoops.Values)
            {
                _sfxLoopPlayer.StopSfxLoop(loop, _cancelFadeSeconds);
            }

            _playingLoops.Clear();
        }

        // 화면이 켜질 때 물결은 이미 글자 중간을 지나고 있어서, 첫 글자부터 새로 시작한 물결을 첫 물결로 센다.
        private void PlayLetterWave(int characterIndex)
        {
            if (_showView.ChosenShow == null)
            {
                return;
            }

            if (characterIndex == FirstCharacter)
            {
                _startedWaveCount++;
            }

            // 화면이 끊겨 여러 글자가 한 프레임에 솟으면 한 번만 내고, 다음 글자가 다음 음을 잇는다.
            LetterWaveSfxCue letterWave = _showView.ChosenShow.Sfx.LetterWave;
            if (_startedWaveCount == 1 && letterWave.HasNote(_letterNote) && Time.frameCount != _lastLetterNoteFrame)
            {
                _sfxPlayer.PlaySfxFromHit(letterWave.Sfx, letterWave.ShapeAt(_letterNote));
                _letterNote++;
                _lastLetterNoteFrame = Time.frameCount;
            }
        }

        private float VolumeScaleAt(LoadingShow show, int playedFrame)
        {
            return show.IsRepeatAt(playedFrame) ? _repeatVolumeScale : 1f;
        }

        private readonly struct DueSfx
        {
            public DueSfx(SfxData sfx, SfxShape shape)
            {
                Sfx = sfx;
                Shape = shape;
            }

            public SfxData Sfx { get; }

            public SfxShape Shape { get; }
        }
    }
}
