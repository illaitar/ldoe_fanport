// PORTED_CLASS: Assets.ContentAddressable.Atlases.UI.UIStableMidImage
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Assets.ContentAddressable.Atlases.UI
{
    public class UIStableMidImage : Image
    {
        public Vector2 Offset = Vector2.one * 0.5f;
        private readonly Vector2[] _uv = new Vector2[6];
        private readonly Vector2[] _vert = new Vector2[6];

        // PORTED_RVA: 0x53cd478
        public UIStableMidImage()
        {
        }

        // PORTED_RVA: 0x53ccb0c
        protected override void OnPopulateMesh(VertexHelper toFill)
        {
            if (hasBorder)
            {
                GenerateStableMidSprite(toFill);
            }
            else
            {
                base.OnPopulateMesh(toFill);
            }
        }

        // PORTED_RVA: 0x53ccb54
        private void GenerateStableMidSprite(VertexHelper toFill)
        {
            Vector4 outer;
            Vector4 inner;
            Vector4 padding;
            Vector4 border;
            Vector2 spriteSize;

            if (overrideSprite != null)
            {
                outer = DataUtility.GetOuterUV(overrideSprite);
                inner = DataUtility.GetInnerUV(overrideSprite);
                padding = DataUtility.GetPadding(overrideSprite);
                border = overrideSprite.border;
                spriteSize = overrideSprite.rect.size;
            }
            else
            {
                outer = Vector4.zero;
                inner = Vector4.zero;
                padding = Vector4.zero;
                border = Vector4.zero;
                spriteSize = Vector2.zero;
            }

            Rect rect = GetPixelAdjustedRect();
            float ppu = multipliedPixelsPerUnit;
            border = GetAdjustedStableMidBorders(border / ppu, rect);
            padding /= multipliedPixelsPerUnit;

            _vert[0] = new Vector2(padding.x, padding.y);
            _vert[5] = new Vector2(rect.width - padding.z, rect.height - padding.w);

            _vert[1] = new Vector2(border.x, border.y);

            float midW = spriteSize.x - border.z - border.x;
            float midH = spriteSize.y - border.w - border.y;
            float midX = border.x + (rect.width - border.z - border.x) * Offset.x - midW * 0.5f;
            float midY = border.y + (rect.height - border.w - border.y) * Offset.y - midH * 0.5f;

            _vert[2] = new Vector2(midX, midY);
            _vert[3] = new Vector2(midX + midW, midY + midH);
            _vert[4] = new Vector2(rect.width - border.z, rect.height - border.w);

            for (int i = 0; i < 6; i++)
            {
                _vert[i].x += rect.x;
                _vert[i].y += rect.y;
            }

            _uv[0] = new Vector2(outer.x, outer.y);
            _uv[1] = new Vector2(inner.x, inner.y);
            _uv[2] = new Vector2(inner.x, inner.y);
            _uv[3] = new Vector2(inner.z, inner.w);
            _uv[4] = new Vector2(inner.z, inner.w);
            _uv[5] = new Vector2(outer.z, outer.w);

            toFill.Clear();

            for (int x = 0; x < 5; x++)
            {
                for (int y = 0; y < 5; y++)
                {
                    AddStableMidQuad(
                        toFill,
                        new Vector2(_vert[x].x, _vert[y].y),
                        new Vector2(_vert[x + 1].x, _vert[y + 1].y),
                        color,
                        new Vector2(_uv[x].x, _uv[y].y),
                        new Vector2(_uv[x + 1].x, _uv[y + 1].y));
                }
            }
        }

        // PORTED_RVA: 0x53cd328
        private void AddStableMidQuad(VertexHelper vertexHelper, Vector2 posMin, Vector2 posMax, Color32 uvColor, Vector2 uvMin, Vector2 uvMax)
        {
            int vertCount = vertexHelper.currentVertCount;

            vertexHelper.AddVert(new Vector3(posMin.x, posMin.y, 0f), uvColor, new Vector2(uvMin.x, uvMin.y));
            vertexHelper.AddVert(new Vector3(posMin.x, posMax.y, 0f), uvColor, new Vector2(uvMin.x, uvMax.y));
            vertexHelper.AddVert(new Vector3(posMax.x, posMax.y, 0f), uvColor, new Vector2(uvMax.x, uvMax.y));
            vertexHelper.AddVert(new Vector3(posMax.x, posMin.y, 0f), uvColor, new Vector2(uvMax.x, uvMin.y));

            vertexHelper.AddTriangle(vertCount, vertCount + 1, vertCount + 2);
            vertexHelper.AddTriangle(vertCount + 2, vertCount + 3, vertCount);
        }

        // PORTED_RVA: 0x53cd0f4
        private Vector4 GetAdjustedStableMidBorders(Vector4 border, Rect adjustedRect)
        {
            Rect rect = rectTransform.rect;
            for (int axis = 0; axis <= 1; axis++)
            {
                if (rect.size[axis] != 0f)
                {
                    float borderScaleRatio = adjustedRect.size[axis] / rect.size[axis];
                    border[axis] *= borderScaleRatio;
                    border[axis + 2] *= borderScaleRatio;
                }

                float combinedBorders = border[axis] + border[axis + 2];
                if (adjustedRect.size[axis] < combinedBorders && combinedBorders != 0f)
                {
                    float borderScaleRatio = adjustedRect.size[axis] / combinedBorders;
                    border[axis] *= borderScaleRatio;
                    border[axis + 2] *= borderScaleRatio;
                }
            }

            return border;
        }
    }
}
