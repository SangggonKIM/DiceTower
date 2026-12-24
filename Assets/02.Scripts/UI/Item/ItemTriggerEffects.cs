using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // 기획서 19-5절 아이템 발동 연출. 굴림 전체 배율(LUCKY 7, SUPERSTAR, DOUBLE UP)은 배너·플래시·히트스톱으로 크게,
    // POT OF GOLD 이자는 인벤토리 칸에서 총 재화로 동전을 날린다.
    public sealed class ItemTriggerEffects : ViewBase, IItemTriggerEvents
    {
        private const float TriggerHitstopSeconds = 0.1f;
        private const float TriggerScreenShake = 0.15f;
        private const float TriggerFlashAlpha = 0.35f;
        private const int InterestCoinCount = 5;
        private const float InterestCoinSpreadSeconds = 0.2f;
        private const float InterestCoinFlightSeconds = 0.5f;
        private const string BannerSeparator = "  ";
        private const string MultiplierPrefix = " x";

        [SerializeField] private RectTransform _coinTarget;
        [SerializeField] private Color _triggerColor = new Color(1f, 0.84f, 0.2f);

        private readonly StringBuilder _bannerBuilder = new StringBuilder();
        private RollService _rollService;
        private IPotOfGoldEvents _potOfGold;
        private IItemSlotPositions _slotPositions;
        private IScreenBanner _screenBanner;
        private IGameFeel _gameFeel;
        private IFlyingIconSpawner _flyingIconSpawner;
        private int _tossTriggerCount;

        public event Action<ItemTrigger> OnItemTriggered;

        public void Construct(
            RollService rollService,
            IPotOfGoldEvents potOfGold,
            IItemSlotPositions slotPositions,
            IScreenBanner screenBanner,
            IGameFeel gameFeel,
            IFlyingIconSpawner flyingIconSpawner)
        {
            _rollService = rollService;
            _potOfGold = potOfGold;
            _slotPositions = slotPositions;
            _screenBanner = screenBanner;
            _gameFeel = gameFeel;
            _flyingIconSpawner = flyingIconSpawner;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollService.OnRollItemsPlanned += CelebrateTossTriggers;
            _rollService.OnRollCompleted += CelebrateCompletionTriggers;
            _potOfGold.OnInterestPaid += FlyInterestCoins;
        }

        protected override void Unsubscribe()
        {
            _rollService.OnRollItemsPlanned -= CelebrateTossTriggers;
            _rollService.OnRollCompleted -= CelebrateCompletionTriggers;
            _potOfGold.OnInterestPaid -= FlyInterestCoins;
        }

        private void CelebrateTossTriggers(ItemRollBonus bonus)
        {
            _tossTriggerCount = bonus.RollTriggers.Count;
            NotifyTriggers(bonus.RollTriggers, 0);
            CelebrateRollMultipliers(bonus.RollTriggers, 0);
        }

        // 결과의 앞쪽은 던질 때 이미 알린 배율이라, 굴림이 끝날 때 새로 생긴 것(DOUBLE UP)만 알린다.
        private void CelebrateCompletionTriggers(RollResult result)
        {
            NotifyTriggers(result.ItemTriggers, _tossTriggerCount);
            CelebrateRollMultipliers(result.ItemTriggers, _tossTriggerCount);
            _tossTriggerCount = 0;
        }

        private void NotifyTriggers(IReadOnlyList<ItemTrigger> triggers, int firstNewIndex)
        {
            for (int triggerIndex = firstNewIndex; triggerIndex < triggers.Count; triggerIndex++)
            {
                OnItemTriggered?.Invoke(triggers[triggerIndex]);
            }
        }

        private void CelebrateRollMultipliers(IReadOnlyList<ItemTrigger> triggers, int firstNewIndex)
        {
            _bannerBuilder.Clear();
            for (int triggerIndex = firstNewIndex; triggerIndex < triggers.Count; triggerIndex++)
            {
                ItemTrigger trigger = triggers[triggerIndex];
                if (!trigger.IsRollMultiplier)
                {
                    continue;
                }

                if (_bannerBuilder.Length > 0)
                {
                    _bannerBuilder.Append(BannerSeparator);
                }

                _bannerBuilder.Append(trigger.Item.Name).Append(MultiplierPrefix).Append(NumberFormatter.FormatMultiplier(trigger.RollMultiplier));
            }

            if (_bannerBuilder.Length == 0)
            {
                return;
            }

            _screenBanner.ShowBanner(_bannerBuilder.ToString(), _triggerColor);
            _gameFeel.FlashScreen(_triggerColor, TriggerFlashAlpha);
            _gameFeel.Hitstop(TriggerHitstopSeconds);
            _gameFeel.AddScreenShake(TriggerScreenShake);
        }

        private void FlyInterestCoins(ItemRow item, double interest)
        {
            OnItemTriggered?.Invoke(new ItemTrigger(item));
            if (!_slotPositions.TryFindSlotPosition(item, out Vector3 slotPosition))
            {
                return;
            }

            for (int coinIndex = 0; coinIndex < InterestCoinCount; coinIndex++)
            {
                float delaySeconds = InterestCoinSpreadSeconds * coinIndex / InterestCoinCount;
                _flyingIconSpawner.FlyIcon(FlyingIconKind.Coin, Color.white, slotPosition, _coinTarget.position, delaySeconds, InterestCoinFlightSeconds, null);
            }
        }
    }
}
