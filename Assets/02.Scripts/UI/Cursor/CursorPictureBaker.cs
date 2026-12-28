using UnityEngine;

namespace Game.UI
{
    // 캔버스가 그리는 커서(그림 + Shadow)와 같은 모습을 텍스처로 굽는다.
    public static class CursorPictureBaker
    {
        // bodySize와 그림자 거리는 기준 해상도 px, pixelsPerUnit은 그 1px이 차지하는 화면 픽셀 수.
        public static Texture2D Bake(Sprite sprite, Vector2 bodySize, Vector2 pivot, CursorPose pose, Color32 shadowColor, float pixelsPerUnit, out Vector2Int tip)
        {
            Quaternion turn = Quaternion.Euler(0f, 0f, pose.Degrees);
            float scale = pose.Scale * pixelsPerUnit;
            var body = new Rect(-Vector2.Scale(bodySize, pivot), bodySize);
            var shadow = new Rect(body.position + pose.ShadowDistance, bodySize);

            Vector2 low = Vector2.zero;
            Vector2 high = Vector2.zero;
            Enclose(body, turn, scale, ref low, ref high);
            Enclose(shadow, turn, scale, ref low, ref high);
            tip = -Vector2Int.FloorToInt(low);
            Vector2Int size = Vector2Int.CeilToInt(high) + tip;

            Color32[] texels = sprite.texture.GetPixels32();
            int textureWidth = sprite.texture.width;
            var pixels = new Color32[size.x * size.y];
            Quaternion turnBack = Quaternion.Inverse(turn);
            for (int y = 0; y < size.y; y++)
            {
                for (int x = 0; x < size.x; x++)
                {
                    var fromTip = new Vector2(x + 0.5f - tip.x, y + 0.5f - tip.y);
                    Vector2 point = (Vector2)(turnBack * fromTip) / scale;
                    Color32 color = Sample(texels, textureWidth, sprite.rect, body, point);
                    if (color.a == 0 && Sample(texels, textureWidth, sprite.rect, shadow, point).a > 0)
                    {
                        color = shadowColor;
                    }

                    pixels[(y * size.x) + x] = color;
                }
            }

            var picture = new Texture2D(size.x, size.y, TextureFormat.RGBA32, false);
            picture.SetPixels32(pixels);
            return picture;
        }

        private static void Enclose(Rect rect, Quaternion turn, float scale, ref Vector2 low, ref Vector2 high)
        {
            for (int cornerIndex = 0; cornerIndex < 4; cornerIndex++)
            {
                var corner = new Vector2(cornerIndex % 2 == 0 ? rect.xMin : rect.xMax, cornerIndex < 2 ? rect.yMin : rect.yMax);
                Vector2 turned = (Vector2)(turn * corner) * scale;
                low = Vector2.Min(low, turned);
                high = Vector2.Max(high, turned);
            }
        }

        private static Color32 Sample(Color32[] texels, int textureWidth, Rect spriteRect, Rect area, Vector2 point)
        {
            if (!area.Contains(point))
            {
                return default;
            }

            Vector2 uv = (point - area.position) / area.size;
            int column = (int)(spriteRect.x + (uv.x * spriteRect.width));
            int row = (int)(spriteRect.y + (uv.y * spriteRect.height));
            return texels[(row * textureWidth) + column];
        }
    }
}
