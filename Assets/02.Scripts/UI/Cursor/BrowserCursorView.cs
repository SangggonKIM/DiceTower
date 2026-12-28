using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 웹에서 커서 그림을 브라우저에 맡긴다. 맡기는 동안에는 캔버스의 그림을 끈다.
    // 화면 끝에 걸친 큰 커서는 브라우저가 기본 화살표로 바꿔 버려서, 그때만 캔버스가 그린다.
    public sealed class BrowserCursorView : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private CursorSkinView _skin;
        [Tooltip("아래부터 위로 겹치는 그림. 맨 아래 그림이 그림자를 드리운다.")]
        [SerializeField] private Image[] _layers;
        [SerializeField] private Shadow _shadow;

        private readonly Dictionary<(Sprite, CursorPose), CursorPicture> _pictures = new Dictionary<(Sprite, CursorPose), CursorPicture>();
        private CursorPictureBaker _baker;
        private float _bakedScale;
        private float _bakedDensity;

        public void Follow(Vector2 position)
        {
            if (!BrowserCursor.IsAvailable)
            {
                return;
            }

            CursorPicture picture = FindOrBakePicture();
            bool isShownByBrowser = picture.FitsOnScreen(position) && BrowserCursor.TryShow(picture.Id);
            if (!isShownByBrowser)
            {
                BrowserCursor.Hide();
            }

            DrawOnCanvas(!isShownByBrowser);
            _skin.transform.localScale = new Vector3(picture.Shrink, picture.Shrink, 1f);
        }

        private void OnDisable()
        {
            BrowserCursor.Hide();
            DrawOnCanvas(true);
        }

        private void DrawOnCanvas(bool isDrawn)
        {
            foreach (Image layer in _layers)
            {
                layer.enabled = isDrawn;
            }
        }

        private CursorPicture FindOrBakePicture()
        {
            float density = BrowserCursor.PixelDensity;
            if (!Mathf.Approximately(_bakedScale, _canvas.scaleFactor) || !Mathf.Approximately(_bakedDensity, density))
            {
                _bakedScale = _canvas.scaleFactor;
                _bakedDensity = density;
                ForgetPictures();
            }

            var key = (_layers[0].sprite, _skin.SteppedPose);
            if (!_pictures.TryGetValue(key, out CursorPicture picture))
            {
                picture = BakePicture(key.Item2);
                _pictures.Add(key, picture);
            }

            return picture;
        }

        private void ForgetPictures()
        {
            foreach (CursorPicture picture in _pictures.Values)
            {
                BrowserCursor.Forget(picture.Id);
            }

            _pictures.Clear();
        }

        private CursorPicture BakePicture(CursorPose pose)
        {
            _baker ??= new CursorPictureBaker(_layers, _shadow.effectColor);
            float shrink = 1f;
            Texture2D texture = _baker.Bake(pose, _bakedScale, out Vector2Int tip);
            float largestSize = Mathf.Floor(BrowserCursor.LargestSize * _bakedDensity);
            int longerSide = Mathf.Max(texture.width, texture.height);
            if (longerSide > largestSize)
            {
                Destroy(texture); // allow-instantiate: 크기를 재고 버리는 텍스처
                shrink = (largestSize - 1f) / longerSide;
                texture = _baker.Bake(pose, _bakedScale * shrink, out tip);
            }

            int id = BrowserCursor.Register(texture.EncodeToPNG(), tip.x, texture.height - tip.y);
            var picture = new CursorPicture(id, new Vector2Int(texture.width, texture.height), tip, shrink);
            Destroy(texture); // allow-instantiate: 자세마다 한 번 굽고 버리는 텍스처
            return picture;
        }
    }
}
