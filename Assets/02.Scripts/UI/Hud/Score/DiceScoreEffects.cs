using System.Collections.Generic;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // 주사위 점수가 붙는 순간 통에서 일어나는 연출: 주사위 팝, +값 글자, 전광판으로 날아가는 젬, 희귀도별 타격.
    public sealed class DiceScoreEffects : MonoBehaviour
    {
        private const int CommonRank = -1;
        private const float CommonEmphasis = 1f;
        private const float MinDiePopStrength = 0.8f;
        private const float MaxDiePopStrength = 1.6f;
        private const string AddedPointsPrefix = "+";

        [Header("+값 글자")]
        [SerializeField] private RarityTextColorTable _pointsColors;
        [Tooltip("주사위 한 변(월드 유닛)에 곱한 값이 글자 크기 배율이다. 주사위가 많아져 작아지면 글자도 작아지고, 1배 밑으로는 줄지 않는다.")]
        [SerializeField, Min(0f)] private float _textScalePerDieSize = 2.8f;
        [Tooltip("글자 하나의 폭(월드 유닛, 1배 기준). 합쳐서 띄우는 글자가 옆 글자와 겹치지 않을 개수를 셀 때 쓴다.")]
        [SerializeField, Min(0.01f)] private float _characterWidth = 0.22f;
        [Tooltip("한 굴림에 띄우는 글자 수의 최대. 이 안이면 주사위마다 띄우고, 넘으면 이웃한 주사위의 점수를 합쳐서 띄운다.")]
        [SerializeField, Min(1)] private int _maxTextsPerRoll = 260;

        [Header("젬")]
        [SerializeField] private Color _commonGemColor = new Color(0.35f, 0.95f, 1f);
        [Tooltip("점수가 한 번 오를 때 날아가는 젬의 최대. 묶인 주사위가 이보다 적으면 주사위 수만큼 난다.")]
        [SerializeField, Min(1)] private int _maxGemsAtOnce = 3;
        [SerializeField, Min(0.05f)] private float _gemFlightSeconds = 0.28f;
        [Tooltip("한 번에 여러 개가 날 때 왼쪽 젬부터 이만큼씩 늦게 출발한다.")]
        [SerializeField, Min(0f)] private float _gemDelaySeconds = 0.03f;

        [Header("화면 흔들림")]
        [Tooltip("점수가 붙은 주사위가 많아질수록 이 세기까지 커진다.")]
        [SerializeField, Min(0f)] private float _maxPileShake = 0.06f;
        [SerializeField, Min(1)] private int _diceForMaxPileShake = 60;

        [Header("희귀도")]
        [SerializeField, Min(0f)] private float _minFlashGapSeconds = 0.4f;
        [Tooltip("약한 것부터 센 것 순서. 없는 희귀도(Common)는 타격이 없다.")]
        [SerializeField]
        private RarityScoreHit[] _rarityHits =
        {
            new RarityScoreHit(
                Rarities.Uncommon,
                1.15f,
                new FeelPulse(0.04f, 0f, true, 0f, new FeelBurst(true, Color.white, 5, 1.6f)),
                new FeelPulse(0f, 0f, true, 0f)),
            new RarityScoreHit(
                Rarities.Rare,
                1.4f,
                new FeelPulse(0.09f, 0f, true, 0f, new FeelBurst(true, Color.white, 14, 2.6f)),
                new FeelPulse(0f, 0.07f, true, 0f)),
            new RarityScoreHit(
                Rarities.Epic,
                1.8f,
                new FeelPulse(0.16f, 0f, true, 0f, new FeelBurst(true, Color.white, 28, 3.6f), new FeelBurst(false, Color.white, 10, 2.6f)),
                new FeelPulse(0f, 0.2f, true, 0.05f)),
            new RarityScoreHit(
                Rarities.Legendary,
                2.3f,
                new FeelPulse(0.26f, 0f, true, 0f, new FeelBurst(true, Color.white, 50, 4.6f), new FeelBurst(false, Color.white, 20, 3.4f)),
                new FeelPulse(0f, 0.36f, true, 0.09f)),
        };

        private IDiceTubPoses _poses;
        private IDiePopper _diePopper;
        private IFloatingTextSpawner _floatingTextSpawner;
        private IFlyingIconSpawner _flyingIconSpawner;
        private IGameFeel _gameFeel;
        private IParticleBurstSpawner _particleBurstSpawner;
        private RollResultView _rollResultView;
        private RollResult _result;
        private int _maxTextsPerStep;
        private int _scoredDiceCount;
        private int _lastFlashRank;
        private float _nextFlashTime;

        public void Construct(
            IDiceTubPoses poses,
            IDiePopper diePopper,
            IFloatingTextSpawner floatingTextSpawner,
            IFlyingIconSpawner flyingIconSpawner,
            IGameFeel gameFeel,
            IParticleBurstSpawner particleBurstSpawner,
            RollResultView rollResultView)
        {
            _poses = poses;
            _diePopper = diePopper;
            _floatingTextSpawner = floatingTextSpawner;
            _flyingIconSpawner = flyingIconSpawner;
            _gameFeel = gameFeel;
            _particleBurstSpawner = particleBurstSpawner;
            _rollResultView = rollResultView;
        }

        public void BeginRoll(RollResult result, int diceStepCount)
        {
            _result = result;
            _maxTextsPerStep = Mathf.Max(1, _maxTextsPerRoll / Mathf.Max(1, diceStepCount));
            _scoredDiceCount = 0;
        }

        // dieIndices: 왼쪽에서 오른쪽 순서. intensity: 지금 점수가 목표에 얼마나 가까운지(0~1).
        public void ShowDiceScored(IReadOnlyList<int> dieIndices, float intensity)
        {
            PopDice(dieIndices, Mathf.Lerp(MinDiePopStrength, MaxDiePopStrength, intensity));
            ShowAddedPoints(dieIndices);
            FlyGems(dieIndices);
            ShakePile(dieIndices.Count);
            HitRarestDie(dieIndices);
        }

        private static string FormatAddedPoints(double addedPoints)
        {
            return AddedPointsPrefix + NumberFormatter.Format(addedPoints);
        }

        private void PopDice(IReadOnlyList<int> dieIndices, float popStrength)
        {
            foreach (int dieIndex in dieIndices)
            {
                _diePopper.PopDie(dieIndex, popStrength * FindEmphasis(FindRarityRank(dieIndex)));
            }
        }

        private void ShowAddedPoints(IReadOnlyList<int> dieIndices)
        {
            int textCount = dieIndices.Count <= _maxTextsPerStep ? dieIndices.Count : Mathf.Min(_maxTextsPerStep, CountTextsThatFit(dieIndices));
            for (int textIndex = 0; textIndex < textCount; textIndex++)
            {
                int start = dieIndices.Count * textIndex / textCount;
                int end = dieIndices.Count * (textIndex + 1) / textCount;
                ShowPointsOfNeighbors(dieIndices, start, end);
            }
        }

        private int CountTextsThatFit(IReadOnlyList<int> dieIndices)
        {
            double addedPoints = 0;
            foreach (int dieIndex in dieIndices)
            {
                addedPoints += _result.DieScores[dieIndex];
            }

            DiePose leftmost = _poses.GetDiePose(dieIndices[0]);
            DiePose rightmost = _poses.GetDiePose(dieIndices[dieIndices.Count - 1]);
            float groupWidth = rightmost.Position.x - leftmost.Position.x + rightmost.Size;
            int characterCount = FormatAddedPoints(addedPoints).Length;
            float textWidth = characterCount * _characterWidth * CalculateTextScale(FindRarestDie(dieIndices, 0, dieIndices.Count));
            return Mathf.Max(1, Mathf.FloorToInt(groupWidth / textWidth));
        }

        // 주사위 가운데에 띄우면 흰 면에 묻혀서 묶음의 맨 위에 띄운다.
        private void ShowPointsOfNeighbors(IReadOnlyList<int> dieIndices, int start, int end)
        {
            double addedPoints = 0;
            float positionSumX = 0f;
            float topY = float.MinValue;
            for (int orderIndex = start; orderIndex < end; orderIndex++)
            {
                int dieIndex = dieIndices[orderIndex];
                DiePose pose = _poses.GetDiePose(dieIndex);
                addedPoints += _result.DieScores[dieIndex];
                positionSumX += pose.Position.x;
                topY = Mathf.Max(topY, pose.Position.y + pose.Size);
            }

            int rarestDie = FindRarestDie(dieIndices, start, end);
            _floatingTextSpawner.ShowText(
                FormatAddedPoints(addedPoints),
                _pointsColors.FindColor(_result.RolledDice[rarestDie].Dice.Rarity),
                new Vector2(positionSumX / (end - start), topY),
                CalculateTextScale(rarestDie));
        }

        private void FlyGems(IReadOnlyList<int> dieIndices)
        {
            Vector3 target = _rollResultView.RollGoldPosition;
            int gemCount = Mathf.Min(_maxGemsAtOnce, dieIndices.Count);
            for (int gemIndex = 0; gemIndex < gemCount; gemIndex++)
            {
                int dieIndex = dieIndices[dieIndices.Count * gemIndex / gemCount];
                Vector2 diePosition = _poses.GetDiePose(dieIndex).Position;
                _flyingIconSpawner.FlyIcon(
                    FlyingIconKind.Gem,
                    FindDieColor(dieIndex, _commonGemColor),
                    new Vector3(diePosition.x, diePosition.y, target.z),
                    target,
                    gemIndex * _gemDelaySeconds,
                    _gemFlightSeconds,
                    null);
            }
        }

        private void ShakePile(int addedDiceCount)
        {
            _scoredDiceCount += addedDiceCount;
            _gameFeel.AddScreenShake(_maxPileShake * Mathf.Clamp01((float)_scoredDiceCount / _diceForMaxPileShake));
        }

        private void HitRarestDie(IReadOnlyList<int> dieIndices)
        {
            int rarestDie = FindRarestDie(dieIndices, 0, dieIndices.Count);
            int rank = FindRarityRank(rarestDie);
            if (rank == CommonRank)
            {
                return;
            }

            Vector2 position = _poses.GetDiePose(rarestDie).Position;
            Color dieColor = FindDieColor(rarestDie, Color.white);
            _rarityHits[rank].HitPulse.Play(_gameFeel, _particleBurstSpawner, position, dieColor);
            if (Time.unscaledTime >= _nextFlashTime || rank > _lastFlashRank)
            {
                _lastFlashRank = rank;
                _nextFlashTime = Time.unscaledTime + _minFlashGapSeconds;
                _rarityHits[rank].FlashPulse.Play(_gameFeel, _particleBurstSpawner, position, dieColor);
            }
        }

        private float CalculateTextScale(int dieIndex)
        {
            return Mathf.Max(1f, _poses.GetDiePose(dieIndex).Size * _textScalePerDieSize) * FindEmphasis(FindRarityRank(dieIndex));
        }

        private int FindRarestDie(IReadOnlyList<int> dieIndices, int start, int end)
        {
            int rarestDie = dieIndices[start];
            for (int orderIndex = start + 1; orderIndex < end; orderIndex++)
            {
                rarestDie = FindRarityRank(dieIndices[orderIndex]) > FindRarityRank(rarestDie) ? dieIndices[orderIndex] : rarestDie;
            }

            return rarestDie;
        }

        private int FindRarityRank(int dieIndex)
        {
            string rarity = _result.RolledDice[dieIndex].Dice.Rarity;
            for (int rank = 0; rank < _rarityHits.Length; rank++)
            {
                if (_rarityHits[rank].Rarity == rarity)
                {
                    return rank;
                }
            }

            return CommonRank;
        }

        private float FindEmphasis(int rarityRank)
        {
            return rarityRank == CommonRank ? CommonEmphasis : _rarityHits[rarityRank].Emphasis;
        }

        private Color FindDieColor(int dieIndex, Color commonColor)
        {
            if (FindRarityRank(dieIndex) == CommonRank)
            {
                return commonColor;
            }

            return ColorUtility.TryParseHtmlString(_result.RolledDice[dieIndex].Dice.Color, out Color dieColor) ? dieColor : commonColor;
        }
    }
}
