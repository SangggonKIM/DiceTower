using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Outgame.Augment;
using UnityEngine;

namespace Game.UI
{
    // 기획서 11절 보유 증강. 얻은 순서대로 술잔에 얼음처럼 띄우고, 같은 증강을 또 얻으면 개수를 올린다.
    public sealed class AugmentIceBoxView : ViewBase, IAugmentIceEvents
    {
        [SerializeField] private AugmentIceView _icePrefab;
        [SerializeField] private RectTransform _iceParent;
        [SerializeField] private RectTransform _stackParent;
        [SerializeField] private AugmentTooltipView _tooltip;
        [Tooltip("얻은 순서대로 놓는 자리(가운데에서 가로, 앞줄 수면에서 세로. 술잔 그림의 픽셀 단위). 세로가 0보다 크면 뒷줄이다.")]
        [SerializeField] private Vector2[] _spots;
        [SerializeField, Range(0f, 1f)] private float _dropSplash = 0.8f;
        [SerializeField, Range(0f, 1f)] private float _stackSplash = 0.45f;

        private readonly List<AugmentIceView> _ices = new List<AugmentIceView>();
        private AugmentManager _augmentManager;
        private IAugmentIconLookup _iconLookup;
        private GameState _state;
        private ILiquorSurface _surface;

        public event Action OnIceSplashed;

        public event Action OnIceHitFloor;

        public event Action<int> OnIceStacked;

        public void Construct(AugmentManager augmentManager, IAugmentIconLookup iconLookup, GameState state, ILiquorSurface surface)
        {
            _augmentManager = augmentManager;
            _iconLookup = iconLookup;
            _state = state;
            _surface = surface;
            _tooltip.Bind(augmentManager);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _state.OnAugmentAdded += AddIce;
            foreach (string augmentId in _state.AugmentIds)
            {
                FindOrCreateIce(augmentId, out _).RenderStack(_augmentManager.CountStacks(augmentId));
            }
        }

        protected override void Unsubscribe()
        {
            _state.OnAugmentAdded -= AddIce;
        }

        private void LateUpdate()
        {
            foreach (AugmentIceView ice in _ices)
            {
                ice.Float(_surface, Time.unscaledDeltaTime);
            }
        }

        private void AddIce(string augmentId)
        {
            AugmentIceView ice = FindOrCreateIce(augmentId, out bool isNew);
            int stackCount = _augmentManager.CountStacks(augmentId);
            ice.RenderStack(stackCount);
            _tooltip.Refresh();
            if (isNew)
            {
                ice.DropIn(() => LandIce(ice));
                return;
            }

            ice.PopStack();
            _surface.Splash(_stackSplash);
            OnIceStacked?.Invoke(stackCount);
        }

        private void LandIce(AugmentIceView ice)
        {
            _surface.Splash(_dropSplash);
            if (ice.IsOnFloor)
            {
                AnnounceFloorHit();
            }
            else
            {
                OnIceSplashed?.Invoke();
            }
        }

        private void AnnounceFloorHit()
        {
            OnIceHitFloor?.Invoke();
        }

        private AugmentIceView FindOrCreateIce(string augmentId, out bool isNew)
        {
            foreach (AugmentIceView ice in _ices)
            {
                if (ice.Augment.Id == augmentId)
                {
                    isNew = false;
                    return ice;
                }
            }

            isNew = true;
            AugmentRow augment = _augmentManager.FindAugment(augmentId);
            Vector2 spot = _spots[_ices.Count % _spots.Length];
            AugmentIceView created = Instantiate(_icePrefab, _iceParent); // allow-instantiate: 증강 종류마다 한 번만 만든다
            created.Bind(augment, _iconLookup.FindIcon(augment), spot, _stackParent, _tooltip.Show, AnnounceFloorHit);
            if (spot.y > 0f)
            {
                created.transform.SetAsFirstSibling();
            }

            _ices.Add(created);
            return created;
        }
    }
}
