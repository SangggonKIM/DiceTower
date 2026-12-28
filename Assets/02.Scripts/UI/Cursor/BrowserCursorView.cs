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
        [SerializeField] private Image _image;
        [SerializeField] private Shadow _shadow;

        private readonly Dictionary<(Sprite, CursorPose), CursorPicture> _pictures = new Dictionary<(Sprite, CursorPose), CursorPicture>();
        private float _bakedScale;
        private int _nextId;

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

            _image.enabled = !isShownByBrowser;
        }

        private void OnDisable()
        {
            BrowserCursor.Hide();
            _image.enabled = true;
        }

        private CursorPicture FindOrBakePicture()
        {
            if (!Mathf.Approximately(_bakedScale, _canvas.scaleFactor))
            {
                _bakedScale = _canvas.scaleFactor;
                _pictures.Clear();
                _nextId = 0;
            }

            var key = (_image.sprite, _skin.SteppedPose);
            if (!_pictures.TryGetValue(key, out CursorPicture picture))
            {
                picture = BakePicture(key.Item1, key.Item2);
                _pictures.Add(key, picture);
            }

            return picture;
        }

        private CursorPicture BakePicture(Sprite sprite, CursorPose pose)
        {
            RectTransform body = _image.rectTransform;
            Texture2D texture = CursorPictureBaker.Bake(sprite, body.rect.size, body.pivot, pose, _shadow.effectColor, _bakedScale, out Vector2Int tip);
            var picture = new CursorPicture(_nextId++, new Vector2Int(texture.width, texture.height), tip);
            BrowserCursor.Register(picture.Id, texture.EncodeToPNG(), tip.x, texture.height - tip.y);
            Destroy(texture); // allow-instantiate: 자세마다 한 번 굽고 버리는 텍스처
            return picture;
        }
    }
}
