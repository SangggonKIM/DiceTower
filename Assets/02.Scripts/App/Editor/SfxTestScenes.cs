using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Effects;
using Game.Ingame;
using Game.UI;
using UnityEngine;

namespace Game.App
{
    // 지금 열려 있는 화면의 실제 연출을 소리와 함께 다시 보는 시험. 연출을 가진 화면이 아니면 할 수 없다.
    public sealed class SfxTestScenes
    {
        private const float PauseSeconds = 0.6f;
        private const int FireworkBurstCount = 30;

        private Sequence _loginSequence;

        public static bool IsLoginScreenOpen
        {
            get { return Find<LoginCinematicView>() != null; }
        }

        public static bool IsGameScreenOpen
        {
            get { return Find<RankUpEffects>() != null; }
        }

        // 연기 → 뚜껑 덮임 → 뚜껑 열림 → 777 → 입력칸으로 돌아오기. 로그인은 하지 않는다.
        public void PlayLoginCinematic(SfxTestAssets assets)
        {
            var cup = Find<DiceCupView>();
            var result = Find<DiceResultView>();
            var form = Find<LoginFormDiceView>();
            var title = Find<GameTitleView>();
            if (_loginSequence != null && _loginSequence.IsActive())
            {
                return;
            }

            float smokeHit = SfxData.HitSecondsOf(assets.FindSfx("sfx_login_smoke"));
            float firstSevenTime = cup.LidOpenSoundSeconds + assets.SyncTimings.LuckySeven.FirstStopSecondsAfterLidSound;
            _loginSequence = DOTween.Sequence()
                .Append(CreateSmoke(assets, smokeHit, form.CreateTransformSequence(), title.CreateVanishSequence()))
                .Append(cup.CreateCloseSequence())
                .AppendInterval(PauseSeconds)
                .Append(DOTween.Sequence().Append(cup.CreateOpenSequence()).Insert(0f, result.CreateLuckySevenSequence(firstSevenTime)))
                .AppendInterval(PauseSeconds)
                .AppendCallback(result.HideHalos)
                .Append(CreateSmoke(assets, smokeHit, form.CreateRestoreSequence(), title.CreateAppearSequence()));
        }

        public static void PlayRankUps(int diceCount)
        {
            var effects = Find<RankUpEffects>();
            IReadOnlyList<DiceRow> diceKinds = GameBootstrapper.Instance.TableManager.Tables.Dice.Dice;
            int shownCount = Mathf.Min(diceCount, GameBootstrapper.Instance.UserDataManager.State.TotalDiceCount);
            for (int dieIndex = 0; dieIndex < shownCount; dieIndex++)
            {
                effects.PlayRankUp(dieIndex, diceKinds[dieIndex % diceKinds.Count]);
            }
        }

        public static void PlayFireworks(int rocketCount)
        {
            var launcher = Find<FireworkLauncher>();
            for (int rocketIndex = 0; rocketIndex < rocketCount; rocketIndex++)
            {
                float positionX = Random.Range(-4f, 4f);
                launcher.LaunchInTurn(new Vector2(positionX, -4.5f), new Vector2(positionX, Random.Range(1f, 4f)), Color.HSVToRGB(Random.value, 0.8f, 1f), FireworkBurstCount);
            }
        }

        // 보유 주사위가 실제로 늘어난다(디버그 키 D와 같다).
        public static void AddFreeDice(int diceCount)
        {
            GameState state = GameBootstrapper.Instance.UserDataManager.State;
            GameTables tables = GameBootstrapper.Instance.TableManager.Tables;
            int addedCount = Mathf.Min(diceCount, tables.Balance.MaxDiceCount - state.TotalDiceCount);
            if (addedCount > 0)
            {
                state.ApplyDiceGrant(new DiceGrant(Enumerable.Repeat(tables.Balance.StartDiceId, addedCount).ToList(), new List<DicePromotion>()));
            }
        }

        private static Sequence CreateSmoke(SfxTestAssets assets, float hitTime, Sequence formSequence, Sequence titleSequence)
        {
            SfxData smokeSfx = assets.FindSfx("sfx_login_smoke");
            return DOTween.Sequence()
                .InsertCallback(0f, () => AudioManager.Instance.PlaySfx(smokeSfx))
                .Insert(hitTime, formSequence)
                .Insert(hitTime, titleSequence);
        }

        private static T Find<T>()
            where T : Component
        {
            return Object.FindAnyObjectByType<T>();
        }
    }
}
