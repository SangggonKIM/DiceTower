using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class DiceSpriteView : MonoBehaviour, IPoolable
    {
        private const int RestingSortingOrder = 0;
        private const int RaisedSortingOrder = 1;
        private const int HaloSortingOrder = -1;

        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private SpriteRenderer _halo;
        [SerializeField] private DiceGlowTable _glows;

        private bool _isVisible = true;
        private bool _hasHalo;

        public void ShowFace(Sprite faceSprite)
        {
            _renderer.sprite = faceSprite;
        }

        public void ShowLook(DieLook look)
        {
            DiceGlow glow = _glows.FindGlow(look.Rarity);
            _renderer.color = look.Tint;
            _renderer.sharedMaterial = glow.DiceMaterial;
            _hasHalo = glow.HaloAlpha > 0f;
            if (_hasHalo)
            {
                Color haloColor = look.Tint;
                haloColor.a = glow.HaloAlpha;
                _halo.color = haloColor;
                _halo.sharedMaterial = glow.HaloMaterial;
            }

            ApplyVisibility();
        }

        public void SetVisible(bool isVisible)
        {
            _isVisible = isVisible;
            ApplyVisibility();
        }

        // 더미 속에서 튀어 오르는 주사위가 다른 주사위에 가리지 않게 앞으로 꺼낸다.
        public void SetRaised(bool isRaised)
        {
            _renderer.sortingOrder = isRaised ? RaisedSortingOrder : RestingSortingOrder;
            _halo.sortingOrder = isRaised ? RestingSortingOrder : HaloSortingOrder;
        }

        public void SetPose(DiePose pose, float spriteWorldSize, Vector2 stretch)
        {
            Transform viewTransform = transform;
            viewTransform.SetLocalPositionAndRotation(pose.Position, Quaternion.Euler(0f, 0f, pose.AngleDegrees));
            float scale = pose.Size / spriteWorldSize;
            viewTransform.localScale = new Vector3(scale * stretch.x, scale * stretch.y, 1f);
        }

        public void OnRentFromPool()
        {
            _isVisible = true;
            ShowLook(DieLook.Wrapped);
            SetRaised(false);
        }

        public void OnReturnToPool()
        {
            _renderer.sprite = null;
        }

        private void ApplyVisibility()
        {
            _renderer.enabled = _isVisible;
            _halo.enabled = _isVisible && _hasHalo;
        }
    }
}
