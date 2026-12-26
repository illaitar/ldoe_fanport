// PORTED_CLASS: frame8.Logic.Misc.Other.UIUtils8
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

namespace frame8.Logic.Misc.Other
{
    public class UIUtils8
    {
        // PORTED_RVA: 0x90249f8
        // PORTED_RVA: 0x9025f04
        public static UIUtils8 Instance { get; } = new UIUtils8();

        // PORTED_RVA: 0x9024a50
        public Vector2 WorldToScreenPointForCanvas(Canvas canvas, Camera camera, Vector3 position)
        {
            return RectTransformUtility.WorldToScreenPoint(canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : camera, position);
        }

        // PORTED_RVA: 0x9024af4
        public Vector2? WorldToCanvasLocalPosition(Canvas canvas, RectTransform canvasRect, Camera camera, Vector3 position)
        {
            Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : camera;
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, position);
            Vector2 localPoint;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, cam, out localPoint))
                return null;
            return localPoint;
        }

        // PORTED_RVA: 0x9024c0c
        public Vector2? ScreenPointToLocalPointInCanvas(Canvas canvas, RectTransform canvasRect, Camera camera, Vector2 screenPoint)
        {
            Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : camera;
            Vector2 localPoint;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, cam, out localPoint))
                return null;
            return localPoint;
        }

        // PORTED_RVA: 0x9024d08
        public Vector3? ScreenPointToWorldPointInCanvas(Canvas canvas, RectTransform canvasRect, Camera camera, Vector2 screenPoint)
        {
            Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : camera;
            Vector3 worldPoint;
            if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(canvasRect, screenPoint, cam, out worldPoint))
                return null;
            return worldPoint;
        }

        // PORTED_RVA: 0x9024e00
        public Vector2 ScreenPointToLocalPointInRectangle(RectTransform rt, PointerEventData pointerEventData)
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, pointerEventData.position, pointerEventData.pressEventCamera, out localPoint);
            return localPoint;
        }

        // PORTED_RVA: 0x9024eac
        public Vector2 GetWorldVectorBetweenCustomLocalPivots(RectTransform firstRT, Vector2 customPivotOnFirstRect01, RectTransform secondRT, Vector2 customPivotOnSecondRect01, Canvas canvas, RectTransform canvasRectTransform)
        {
            Vector2 firstLocal = firstRT.ConvertPointNormalizedBySizeToLocalPoint(customPivotOnFirstRect01);
            Vector2 secondLocal = secondRT.ConvertPointNormalizedBySizeToLocalPoint(customPivotOnSecondRect01);
            Vector2 firstWorld = firstRT.TransformPoint(firstLocal);
            Vector2 secondWorld = secondRT.TransformPoint(secondLocal);
            return secondWorld - firstWorld;
        }

        // PORTED_RVA: 0x902504c
        public void BringRectToAnchorsFor(Transform[] transforms)
        {
            for (int i = 0; i < transforms.Length; i++)
                BringRectToAnchorsFor(transforms[i]);
        }

        // PORTED_RVA: 0x90250a8
        public void BringRectToAnchorsFor(Transform transform)
        {
            var rt = transform as RectTransform;
            if (rt != null)
            {
                rt.offsetMax = Vector2.zero;
                rt.offsetMin = Vector2.zero;
            }
        }

        // PORTED_RVA: 0x90251ac
        public void BringAnchorsToRectFor(Transform[] transforms)
        {
            for (int i = 0; i < transforms.Length; i++)
                BringAnchorsToRectFor(transforms[i]);
        }

        // PORTED_RVA: 0x9025208
        public void BringAnchorsToRectFor(Transform transform)
        {
            var rt = transform as RectTransform;
            if (transform != null)
            {
                var parentRT = rt.parent as RectTransform;
                if (parentRT == null)
                {
                    rt.anchorMin = Vector2.zero;
                    rt.anchorMax = Vector2.one;
                }
                else
                {
                    Vector2 size = rt.rect.size;
                    Vector2 parentSize = parentRT.rect.size;
                    Vector2 bl = rt.GetBottomLeftCornerDisplacementFromParentBottomLeftCorner();
                    if (parentSize.x > 0f && parentSize.y > 0f)
                    {
                        rt.anchorMin = new Vector2(Mathf.Clamp01(bl.x / parentSize.x), Mathf.Clamp01(bl.y / parentSize.y));
                        rt.anchorMax = new Vector2(Mathf.Clamp01((bl.x + size.x) / parentSize.x), Mathf.Clamp01((bl.y + size.y) / parentSize.y));
                    }
                }
                rt.offsetMax = Vector2.zero;
                rt.offsetMin = Vector2.zero;
            }
        }

        // PORTED_RVA: 0x9025610
        public void GrowSizeDirectionally(RectTransform rectTransform, RectTransform.Edge edge, float amount)
        {
            bool vertical = edge == RectTransform.Edge.Top || edge == RectTransform.Edge.Bottom;
            RectTransform.Axis axis = vertical ? RectTransform.Axis.Vertical : RectTransform.Axis.Horizontal;
            float size = vertical ? rectTransform.rect.size.y : rectTransform.rect.size.x;
            rectTransform.SetSizeWithCurrentAnchors(axis, size + amount);

            Vector3 offset = Vector3.zero;
            float half = amount * 0.5f;
            if (vertical)
                offset.y = edge == RectTransform.Edge.Top ? offset.y + half : offset.y - half;
            else
                offset.x = edge == RectTransform.Edge.Right ? offset.x + half : offset.x - half;

            rectTransform.localPosition += offset;
        }

        // PORTED_RVA: 0x9025738
        public UIVertex[] GetCharQuadVertsInObjectSpaceUnscaledByCanvas(Text textComp, int charIndex)
        {
            if (charIndex >= textComp.text.Length)
                return null;
            var textGen = textComp.cachedTextGenerator;
            int startIndex = charIndex * 4;
            if (startIndex >= textGen.vertexCount)
                return null;
            var verts = new UIVertex[4];
            var allVerts = textGen.verts;
            verts[0] = allVerts[startIndex];
            verts[1] = allVerts[startIndex + 1];
            verts[2] = allVerts[startIndex + 2];
            verts[3] = allVerts[startIndex + 3];
            return verts;
        }

        // PORTED_RVA: 0x9025a1c
        public void GetUITextCharQuadVertsPositionsInObjectSpaceScaledByCanvas(Text textComp, int charIndex, out Vector3[] positions)
        {
            var verts = GetCharQuadVertsInObjectSpaceUnscaledByCanvas(textComp, charIndex);
            if (verts == null)
            {
                positions = null;
                return;
            }
            positions = new Vector3[verts.Length];
            float scaleFactor = textComp.canvas.scaleFactor;
            for (int i = 0; i < positions.Length; i++)
                positions[i] = verts[i].position / scaleFactor;
        }

        // PORTED_RVA: 0x9025b40
        public Vector3[] GetCharQuadVertsPositionsInObjectSpaceScaledByCanvas(Text textComp, int charIndex)
        {
            Vector3[] positions;
            GetUITextCharQuadVertsPositionsInObjectSpaceScaledByCanvas(textComp, charIndex, out positions);
            return positions;
        }

        // PORTED_RVA: 0x9025b58
        public Vector3[] GetCharQuadVertsPositionsInWorldSpaceScaledByCanvas(Text textComp, int charIndex)
        {
            Vector3[] positions;
            GetUITextCharQuadVertsPositionsInObjectSpaceScaledByCanvas(textComp, charIndex, out positions);
            if (positions == null)
                return null;
            Transform tr = textComp.transform;
            positions[0] = tr.TransformPoint(positions[0]);
            positions[1] = tr.TransformPoint(positions[1]);
            positions[2] = tr.TransformPoint(positions[2]);
            positions[3] = tr.TransformPoint(positions[3]);
            return positions;
        }

        // PORTED_RVA: 0x9025c64
        public Vector3? GetCharQuadCenterPositionInObjectSpaceScaledByCanvas(Text textComp, int charIndex)
        {
            Vector3[] positions;
            GetUITextCharQuadVertsPositionsInObjectSpaceScaledByCanvas(textComp, charIndex, out positions);
            if (positions == null)
                return null;
            return (positions[0] + positions[1] + positions[2] + positions[3]) / 4f;
        }

        // PORTED_RVA: 0x9025d5c
        public Vector3? GetCharQuadCenterPositionInWorldSpaceScaledByCanvas(Text textComp, int charIndex)
        {
            Vector3[] positions = GetCharQuadVertsPositionsInWorldSpaceScaledByCanvas(textComp, charIndex);
            if (positions == null)
                return null;
            return (positions[0] + positions[1] + positions[2] + positions[3]) / 4f;
        }

        // PORTED_RVA: 0x9025e44
        public Vector3? GetCharQuadCenterLeftPositionInWorldSpaceScaledByCanvas(Text textComp, int charIndex)
        {
            Vector3[] positions = GetCharQuadVertsPositionsInWorldSpaceScaledByCanvas(textComp, charIndex);
            if (positions == null)
                return null;
            return (positions[0] + positions[3]) / 2f;
        }

        // PORTED_RVA: 0x9025efc
        public UIUtils8()
        {
        }
    }
}
