// PORTED_CLASS: Kefir.Runtime.UI.CombineSprites.CombineSpriteUtility
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Kefir.Runtime.UI.CombineSprites
{
    public static class CombineSpriteUtility
    {
        // PORTED_RVA: 0x88ad978
        public static readonly float ROTATION_SCALE = 100f;

        // PORTED_RVA: 0x88ac888
        public static bool IsCombinedSprite(Sprite sprite)
        {
            return sprite.border.z < 0f;
        }

        // PORTED_RVA: 0x88ac8ac
        public static void AddCombineSprite(Sprite combineSprite, Color tint, RectTransform rectTransform, VertexHelper vertexHelper, bool preserveAspect, int drawingMask)
        {
            AddCombineSprite(combineSprite.vertices, combineSprite, tint, rectTransform, vertexHelper, preserveAspect, drawingMask);
        }

        // PORTED_RVA: 0x88acda8
        public static void AddCombineSprite(Vector2[] vertices, Sprite combineSprite, Color tint, RectTransform rectTransform, VertexHelper vertexHelper, bool preserveAspect, int drawingMask)
        {
            if (vertices.Length % 7 != 0)
            {
                Debug.LogError(string.Format("CombineSprite: invalid vertices count in specified sprite: '{0}'", combineSprite.name));
                return;
            }

            float width = rectTransform.rect.width;
            float height = rectTransform.rect.height;
            float borderX = combineSprite.border.x;
            float borderY = combineSprite.border.y;
            Vector2 scale = new Vector2(width / borderX, height / borderY);
            Vector2 drawSize = new Vector2(width, height);
            if (preserveAspect)
            {
                scale = GetAspectSize(scale, Vector2.one);
                drawSize = new Vector2(borderX * scale.x, borderY * scale.y);
            }

            float offsetX = width * (0.5f - rectTransform.pivot.x);
            float offsetY = height * (0.5f - rectTransform.pivot.y);

            for (int i = 0; i < vertices.Length; i += 7)
            {
                if (!IsDrawing(drawingMask, i / 7))
                {
                    continue;
                }

                Vector2 pos = vertices[i] * combineSprite.pixelsPerUnit;
                Vector2 size = vertices[i + 1] * combineSprite.pixelsPerUnit;
                Vector2 rotAndChannel = vertices[i + 2] * combineSprite.pixelsPerUnit;
                Vector2 colorRG = vertices[i + 3] * combineSprite.pixelsPerUnit;
                Vector2 colorBA = vertices[i + 4] * combineSprite.pixelsPerUnit;
                Vector2 uvPos = vertices[i + 5] * combineSprite.pixelsPerUnit;
                Vector2 uvSize = vertices[i + 6] * combineSprite.pixelsPerUnit;

                Color color = UIColorExtension.GetPreparedColor(
                    new Color(tint.r * colorRG.x, tint.g * colorRG.y, tint.b * colorBA.x, tint.a * colorBA.y),
                    Mathf.RoundToInt(rotAndChannel.y));

                AddCombineSpriteRect(
                    new Vector2(offsetX + (scale.x * pos.x - drawSize.x), offsetY + (scale.y * pos.y - drawSize.y)),
                    -rotAndChannel.x * ROTATION_SCALE,
                    new Vector2(scale.x * size.x * 0.5f, scale.y * size.y * 0.5f),
                    color,
                    new Rect(uvPos.x, uvPos.y, uvSize.x, uvSize.y),
                    vertexHelper);
            }
        }

        // PORTED_RVA: 0x88ad46c
        public static Vector2 GetAspectSize(Vector2 parent, Vector2 child)
        {
            if (parent.x > 0f && parent.y > 0f)
            {
                float ratio = child.x / child.y;
                if (parent.x / parent.y < ratio)
                {
                    parent.y = parent.x * (1f / ratio);
                }
                else
                {
                    parent.x = parent.y * ratio;
                }
            }

            return parent;
        }

        // PORTED_RVA: 0x88ad4a4
        public static bool IsDrawing(int drawingMask, int index)
        {
            return ((drawingMask >> index) & 1) != 0;
        }

        // PORTED_RVA: 0x88ad4b0
        public static void AddCombineSpriteRect(Vector2 position, float rotation, Vector2 size, Color32 color, Rect uv, VertexHelper vertexHelper)
        {
            Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.Euler(0f, 0f, rotation), size);
            int idx0 = vertexHelper.currentVertCount;
            int idx1 = vertexHelper.currentVertCount + 1;
            int idx2 = vertexHelper.currentVertCount + 2;
            int idx3 = vertexHelper.currentVertCount + 3;

            vertexHelper.AddTriangle(idx0, idx1, idx2);
            vertexHelper.AddTriangle(idx2, idx3, idx0);

            vertexHelper.AddVert(default(UIVertex));
            vertexHelper.AddVert(default(UIVertex));
            vertexHelper.AddVert(default(UIVertex));
            vertexHelper.AddVert(default(UIVertex));

            UIVertex vert0 = default(UIVertex);
            vert0.position = matrix.MultiplyPoint3x4(new Vector3(-1f, -1f, 0f));
            vert0.color = color;
            vert0.uv0 = new Vector2(uv.x, uv.y);
            vertexHelper.SetUIVertex(vert0, idx0);

            UIVertex vert1 = default(UIVertex);
            vert1.position = matrix.MultiplyPoint3x4(new Vector3(-1f, 1f, 0f));
            vert1.color = color;
            vert1.uv0 = new Vector2(uv.x, uv.yMax);
            vertexHelper.SetUIVertex(vert1, idx1);

            UIVertex vert2 = default(UIVertex);
            vert2.position = matrix.MultiplyPoint3x4(new Vector3(1f, 1f, 0f));
            vert2.color = color;
            vert2.uv0 = new Vector2(uv.xMax, uv.yMax);
            vertexHelper.SetUIVertex(vert2, idx2);

            UIVertex vert3 = default(UIVertex);
            vert3.position = matrix.MultiplyPoint3x4(new Vector3(1f, -1f, 0f));
            vert3.color = color;
            vert3.uv0 = new Vector2(uv.xMax, uv.y);
            vertexHelper.SetUIVertex(vert3, idx3);
        }

        // PORTED_RVA: 0x88ad8f0
        public static int SetDrawingMaskByIndex(int drawingMask, int index, bool value)
        {
            if (value)
            {
                return drawingMask | (1 << index);
            }

            return drawingMask ^ (IsDrawing(drawingMask, index) ? (1 << index) : 0);
        }
    }
}
