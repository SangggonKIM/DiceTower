using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class DiceSpriteView : MonoBehaviour, IPoolable
    {
        [SerializeField] private SpriteRenderer _renderer;

        public void ShowFace(Sprite faceSprite)
        {
            _renderer.sprite = faceSprite;
        }

        public void SetTint(Color tint)
        {
            _renderer.color = tint;
        }

        public void SetVisible(bool isVisible)
        {
            _renderer.enabled = isVisible;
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
            _renderer.color = Color.white;
            _renderer.enabled = true;
        }

        public void OnReturnToPool()
        {
            _renderer.sprite = null;
        }
    }
}
