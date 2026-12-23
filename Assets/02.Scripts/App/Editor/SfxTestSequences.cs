using DG.Tweening;
using Game.Common;
using Game.Ingame;
using UnityEngine;

namespace Game.App
{
    // 화면 없이 소리만 게임과 같은 시각표로 내 보는 시험. 시각·음높이는 모두 SfxSyncTimings에서 읽는다.
    public sealed class SfxTestSequences
    {
        private const float FireworkRiseSeconds = 0.75f;

        private readonly SfxTestAssets _assets;
        private Sequence _sequence;
        private RankUpCascade _cascade;

        public SfxTestSequences(SfxTestAssets assets)
        {
            _assets = assets;
        }

        public void PlayLuckySeven(ISfxPlayer sfxPlayer)
        {
            InsertLuckySeven(Begin(), sfxPlayer, 0f);
        }

        public void PlayLidThenLuckySeven(ISfxPlayer sfxPlayer)
        {
            SfxData lidOpen = _assets.FindSfx("sfx_login_lid_open");
            Sequence sequence = Begin();
            sequence.InsertSfx(SfxData.HitSecondsOf(lidOpen), sfxPlayer, lidOpen);
            InsertLuckySeven(sequence, sfxPlayer, _assets.SyncTimings.LuckySeven.FirstStopSecondsAfterLidSound);
        }

        public void PlayRankUps(ISfxPlayer sfxPlayer, int diceCount)
        {
            StopAll();
            _cascade = new RankUpCascade(_assets.SyncTimings.RankUp, sfxPlayer, _assets.FindSfx("sfx_rank_up"), dice => { }, dieIndex => { });
            for (int dieIndex = 0; dieIndex < diceCount; dieIndex++)
            {
                _cascade.Add(dieIndex);
            }

            _cascade.StartAdded();
        }

        public void PlayFireworks(ISfxPlayer sfxPlayer, int rocketCount)
        {
            FireworkTimings timings = _assets.SyncTimings.Firework;
            SfxData launchSfx = _assets.FindSfx("sfx_firework_launch");
            SfxData burstSfx = _assets.FindSfx("sfx_firework_burst");
            Sequence sequence = Begin();
            float launchTime = 0f;
            for (int rocketIndex = 0; rocketIndex < rocketCount; rocketIndex++)
            {
                sequence.InsertSfx(launchTime, sfxPlayer, launchSfx);
                sequence.InsertCallback(launchTime + FireworkRiseSeconds, () => sfxPlayer.PlaySfx(burstSfx, timings.PickBurstShape()));
                launchTime += timings.PickLaunchGapSeconds();
            }
        }

        public void PlayItemDiscard(ISfxPlayer sfxPlayer)
        {
            sfxPlayer.PlaySfx(_assets.FindSfx("sfx_item_swap"), SfxShape.Original, _assets.SyncTimings.ItemSwap.DiscardSpan);
        }

        public void PlaySingleFreeDie(ISfxPlayer sfxPlayer)
        {
            SfxData rainSfx = _assets.FindSfx("sfx_genesis_rain");
            sfxPlayer.PlaySfx(rainSfx, SfxShape.Original, _assets.SyncTimings.GenesisRain.SingleWaveSpanFrom(SfxData.HitSecondsOf(rainSfx)));
        }

        public void PlayItemGetWithNew(ISfxPlayer sfxPlayer)
        {
            SfxData itemGetSfx = _assets.FindSfx("sfx_item_get");
            SfxData codexNewSfx = _assets.FindSfx("sfx_codex_new");
            CodexNewTimings timings = _assets.SyncTimings.CodexNew;
            Begin()
                .InsertCallback(0f, () => sfxPlayer.PlaySfx(itemGetSfx))
                .InsertSfx(SfxData.HitSecondsOf(itemGetSfx) + timings.SecondsAfterRevealHit, sfxPlayer, codexNewSfx, timings.ShapeWithRevealOf(codexNewSfx));
        }

        // 버튼을 아주 빠르게 연타한 상황. 동시 재생 제한과 최소 간격이 듣는지 확인한다.
        public void PlayRapidly(ISfxPlayer sfxPlayer, SfxData sfx, int count, float gapSeconds)
        {
            Sequence sequence = Begin();
            for (int order = 0; order < count; order++)
            {
                sequence.InsertCallback(order * gapSeconds, () => sfxPlayer.PlaySfx(sfx));
            }
        }

        public void StopAll()
        {
            _sequence?.Kill();
            _cascade?.CancelScheduled();
        }

        private Sequence Begin()
        {
            StopAll();
            _sequence = DOTween.Sequence().SetUpdate(true);
            return _sequence;
        }

        private void InsertLuckySeven(Sequence sequence, ISfxPlayer sfxPlayer, float firstStopTime)
        {
            LuckySevenTimings timings = _assets.SyncTimings.LuckySeven;
            SfxData sevenSfx = _assets.FindSfx("sfx_login_777");
            SfxData chordSfx = _assets.FindSfx("sfx_codex_new");
            for (int sevenIndex = 0; sevenIndex <= timings.LastStopIndex; sevenIndex++)
            {
                SfxCue stop = timings.StopAt(sevenIndex);
                sequence.InsertSfx(firstStopTime + stop.Seconds, sfxPlayer, sevenSfx, stop.ShapeOf(sevenSfx));
            }

            float lastStopTime = firstStopTime + timings.StopAt(timings.LastStopIndex).Seconds;
            sequence.InsertSfx(lastStopTime, sfxPlayer, chordSfx, timings.ChordShapeOf(chordSfx));
        }
    }
}
