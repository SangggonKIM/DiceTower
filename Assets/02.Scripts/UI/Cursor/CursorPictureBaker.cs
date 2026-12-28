using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 캔버스가 겹쳐 그리는 커서(그림들 + 맨 아래 그림의 Shadow)와 같은 모습을 텍스처로 굽는다.
    public sealed class CursorPictureBaker
    {
        private readonly Dictionary<Texture2D, Color32[]> _texelsByTexture = new Dictionary<Texture2D, Color32[]>();
        private readonly Image[] _layers;
        private readonly Color32 _shadowColor;

        // layers는 아래부터 위로, 모두 같은 자리와 크기여야 한다.
        public CursorPictureBaker(Image[] layers, Color32 shadowColor)
        {
            _layers = layers;
            _shadowColor = shadowColor;
        }

        // pixelsPerUnit은 기준 해상도 1px이 차지하는 화면 픽셀 수, tip은 구운 그림의 왼쪽 아래에서 가리키는 지점까지.
        public Texture2D Bake(CursorPose pose, float pixelsPerUnit, out Vector2Int tip)
        {
            float scale = pose.Scale * pixelsPerUnit;
            float radians = pose.Degrees * Mathf.Deg2Rad;
            var right = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            var up = new Vector2(-right.y, right.x);
            RectTransform layerTransform = _layers[0].rectTransform;
            Vector2 bodySize = layerTransform.rect.size;
            var body = new Rect(-Vector2.Scale(bodySize, layerTransform.pivot), bodySize);
            var shadow = new Rect(body.position + pose.ShadowDistance, bodySize);

            Vector2 low = Vector2.zero;
            Vector2 high = Vector2.zero;
            Enclose(body, right * scale, up * scale, ref low, ref high);
            Enclose(shadow, right * scale, up * scale, ref low, ref high);
            Vector2Int origin = Vector2Int.FloorToInt(low);
            Vector2Int size = Vector2Int.CeilToInt(high) - origin;

            LayerTexels[] layers = System.Array.ConvertAll(_layers, layer => new LayerTexels(layer.sprite, FindTexels(layer.sprite.texture)));
            var pixels = new Color32[size.x * size.y];
            Vector2Int inkLow = size;
            Vector2Int inkHigh = Vector2Int.zero;
            for (int y = 0; y < size.y; y++)
            {
                for (int x = 0; x < size.x; x++)
                {
                    var fromTip = new Vector2(x + 0.5f + origin.x, y + 0.5f + origin.y);
                    Vector2 point = new Vector2(Vector2.Dot(fromTip, right), Vector2.Dot(fromTip, up)) / scale;
                    Color32 color = ColorAt(layers, point, body, shadow);
                    if (color.a > 0)
                    {
                        pixels[(y * size.x) + x] = color;
                        inkLow = Vector2Int.Min(inkLow, new Vector2Int(x, y));
                        inkHigh = Vector2Int.Max(inkHigh, new Vector2Int(x + 1, y + 1));
                    }
                }
            }

            tip = -origin - inkLow;
            return CutOut(pixels, size.x, inkLow, inkHigh - inkLow);
        }

        private static void Enclose(Rect rect, Vector2 right, Vector2 up, ref Vector2 low, ref Vector2 high)
        {
            for (int cornerIndex = 0; cornerIndex < 4; cornerIndex++)
            {
                float x = cornerIndex % 2 == 0 ? rect.xMin : rect.xMax;
                float y = cornerIndex < 2 ? rect.yMin : rect.yMax;
                Vector2 turned = (right * x) + (up * y);
                low = Vector2.Min(low, turned);
                high = Vector2.Max(high, turned);
            }
        }

        // 브라우저 커서는 크기 제한이 있어서 투명한 여백을 잘라 낸다.
        private static Texture2D CutOut(Color32[] pixels, int width, Vector2Int low, Vector2Int size)
        {
            var cut = new Color32[size.x * size.y];
            for (int y = 0; y < size.y; y++)
            {
                System.Array.Copy(pixels, ((low.y + y) * width) + low.x, cut, y * size.x, size.x);
            }

            var picture = new Texture2D(size.x, size.y, TextureFormat.RGBA32, false);
            picture.SetPixels32(cut);
            return picture;
        }

        private Color32 ColorAt(LayerTexels[] layers, Vector2 point, Rect body, Rect shadow)
        {
            for (int layerIndex = layers.Length - 1; layerIndex >= 0; layerIndex--)
            {
                Color32 color = layers[layerIndex].Sample(body, point);
                if (color.a > 0)
                {
                    return color;
                }
            }

            return layers[0].Sample(shadow, point).a > 0 ? _shadowColor : default;
        }

        private Color32[] FindTexels(Texture2D texture)
        {
            if (!_texelsByTexture.TryGetValue(texture, out Color32[] texels))
            {
                texels = texture.GetPixels32();
                _texelsByTexture.Add(texture, texels);
            }

            return texels;
        }

        private readonly struct LayerTexels
        {
            private readonly Color32[] _texels;
            private readonly int _textureWidth;
            private readonly Rect _spriteRect;

            public LayerTexels(Sprite sprite, Color32[] texels)
            {
                _texels = texels;
                _textureWidth = sprite.texture.width;
                _spriteRect = sprite.rect;
            }

            public Color32 Sample(Rect area, Vector2 point)
            {
                if (!area.Contains(point))
                {
                    return default;
                }

                Vector2 uv = (point - area.position) / area.size;
                int column = (int)(_spriteRect.x + (uv.x * _spriteRect.width));
                int row = (int)(_spriteRect.y + (uv.y * _spriteRect.height));
                return _texels[(row * _textureWidth) + column];
            }
        }
    }
}
