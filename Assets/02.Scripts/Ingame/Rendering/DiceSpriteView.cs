using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class DiceSpriteView : MonoBehaviour, IPoolable
    {
        private const int RestingSortingOrder = 0;
        private const int RaisedSortingOrder = 1;

        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Material _prismMaterial;

        private Material _plainMaterial;

        public void ShowFace(Sprite faceSprite)
        {
            _renderer.sprite = faceSprite;
        }

        public void ShowLook(DieLook look)
        {
            _renderer.color = look.Tint;
            _renderer.sharedMaterial = look.IsPrismatic ? _prismMaterial : _plainMaterial;
        }

        public void SetVisible(bool isVisible)
        {
            _renderer.enabled = isVisible;
        }

        // 더미 속에서 튀어 오르는 주사위가 다른 주사위에 가리지 않게 앞으로 꺼낸다.
        public void SetRaised(bool isRaised)
        {
            _renderer.sortingOrder = isRaised ? RaisedSortingOrder : RestingSortingOrder;
        }

        public void SetPose(DiePose pose, float spriteWorldSize)
        {
            Transform viewTransform = transform;
            viewTransform.SetLocalPositionAndRotation(pose.Position, Quaternion.Euler(0f, 0f, pose.AngleDegrees));
            float scale = pose.Size / spriteWorldSize;
            viewTransform.localScale = new Vector3(scale, scale, 1f);
        }

        public void OnRentFromPool()
        {
            ShowLook(DieLook.Plain);
            _renderer.enabled = true;
            SetRaised(false);
        }

        public void OnReturnToPool()
        {
            _renderer.sprite = null;
        }

        private void Awake()
        {
            _plainMaterial = _renderer.sharedMaterial;
        }
    }
}
