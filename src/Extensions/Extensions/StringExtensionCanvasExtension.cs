// PORTED_CLASS: Extensions.StringExtensionCanvasExtension
using UnityEngine;

namespace Extensions
{
    public static class StringExtensionCanvasExtension
    {
        // PORTED_RVA: 0x6097d8c
        public static float GetCanvasScaleX(Camera camera, int canvasWidth)
        {
            Vector3 p = camera.ScreenToWorldPoint(new Vector3(camera.pixelWidth, 0f, 0f));
            return (p.x - camera.transform.position.x) * 2f / canvasWidth;
        }

        // PORTED_RVA: 0x6097e04
        public static float GetCanvasScaleY(Camera camera, int canvasHeight)
        {
            Vector3 p = camera.ScreenToWorldPoint(new Vector3(0f, camera.pixelHeight, 0f));
            return (p.y - camera.transform.position.y) * 2f / canvasHeight;
        }

        // PORTED_RVA: 0x6097e7c
        public static void RescaleCanvas(this Canvas canvas)
        {
            Camera cam = canvas.worldCamera;
            float scale = GetCanvasScaleX(cam, (int)canvas.pixelRect.width);
            RectTransform rt = (RectTransform)canvas.transform;
            rt.localScale = Vector3.one * scale;
            rt.SetHeight(rt.rect.width / cam.aspect);
        }

        // PORTED_RVA: 0x609805c
        public static void SetLeft(this RectTransform rt, float left)
        {
            rt.offsetMin = new Vector2(left, rt.offsetMin.y);
        }

        // PORTED_RVA: 0x6098094
        public static void SetRight(this RectTransform rt, float right)
        {
            rt.offsetMax = new Vector2(-right, rt.offsetMax.y);
        }

        // PORTED_RVA: 0x60980cc
        public static void SetTop(this RectTransform rt, float top)
        {
            rt.offsetMax = new Vector2(rt.offsetMax.x, -top);
        }

        // PORTED_RVA: 0x6098104
        public static void SetBottom(this RectTransform rt, float bottom)
        {
            rt.offsetMin = new Vector2(rt.offsetMin.x, bottom);
        }

        // PORTED_RVA: 0x609813c
        public static void SetWidth(this RectTransform trans, float newSize)
        {
            trans.SetSize(new Vector2(newSize, trans.rect.size.y));
        }

        // PORTED_RVA: 0x6097fdc
        public static void SetHeight(this RectTransform trans, float newSize)
        {
            trans.SetSize(new Vector2(trans.rect.size.x, newSize));
        }

        // PORTED_RVA: 0x60981bc
        public static void SetSize(this RectTransform trans, Vector2 newSize)
        {
            Vector2 oldSize = trans.rect.size;
            Vector2 deltaSize = newSize - oldSize;
            trans.offsetMin -= new Vector2(deltaSize.x * trans.pivot.x, deltaSize.y * trans.pivot.y);
            trans.offsetMax += new Vector2(deltaSize.x * (1f - trans.pivot.x), deltaSize.y * (1f - trans.pivot.y));
        }

        // PORTED_RVA: 0x60982f0
        public static void SetSafeActive(this GameObject go, bool active)
        {
            if (go.activeSelf != active)
            {
                go.SetActive(active);
            }
        }

        // PORTED_RVA: 0x6098340
        public static Vector3 PositionFromTransfToRectTransf(this Canvas canvas, Vector3 position, Camera worldCamera)
        {
            Vector3 result = Vector3.zero;
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                return worldCamera.WorldToScreenPoint(position);
            }
            if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                Vector2 localPoint = Vector2.zero;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, worldCamera.WorldToScreenPoint(position), canvas.worldCamera, out localPoint);
                return canvas.transform.TransformPoint(localPoint);
            }
            return result;
        }

        // PORTED_RVA: 0x6098560
        public static Vector3 PositionFromMouseToRectTransform(this Canvas _Canvas, Camera _Cam)
        {
            Vector3 result = Vector3.zero;
            if (_Canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                return Input.mousePosition;
            }
            if (_Canvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                Vector2 localPoint = Vector2.zero;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(_Canvas.transform as RectTransform, Input.mousePosition, _Cam, out localPoint);
                return _Canvas.transform.TransformPoint(localPoint);
            }
            return result;
        }

        // PORTED_RVA: 0x6098720
        public static Vector3 PositionFromMouseToRectTransform(this Canvas _Canvas, Vector2 _MousePosition)
        {
            Camera cam = _Canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _Canvas.worldCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_Canvas.transform as RectTransform, _MousePosition, cam, out Vector2 localPoint);
            return localPoint;
        }

        // PORTED_RVA: 0x6098824
        public static Vector3 PositionFromRectTransformToTransform(this Canvas _Canvas, Vector3 _Position, Camera _Cam)
        {
            Vector3 result = Vector3.zero;
            if (_Canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                return _Cam.ScreenToWorldPoint(_Position);
            }
            if (_Canvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                RectTransformUtility.ScreenPointToWorldPointInRectangle(_Canvas.transform as RectTransform, _Cam.WorldToScreenPoint(_Position), _Cam, out result);
                return result;
            }
            return result;
        }

        // PORTED_RVA: 0x60989e0
        public static Vector2 PositionFromRectTransformToRectTransform(RectTransform from, RectTransform to)
        {
            Vector2 fromPivotOffset = new Vector2(from.rect.width * from.pivot.x + from.rect.xMin, from.rect.height * from.pivot.y + from.rect.yMin);
            Vector2 screenP = RectTransformUtility.WorldToScreenPoint(null, from.position);
            screenP += fromPivotOffset;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(to, screenP, null, out Vector2 localPoint);
            Vector2 toPivotOffset = new Vector2(to.rect.width * to.pivot.x + to.rect.xMin, to.rect.height * to.pivot.y + to.rect.yMin);
            return to.anchoredPosition + localPoint - toPivotOffset;
        }

        // PORTED_RVA: 0x6098bd4
        public static bool ExceedsRectTransformOnXAxis(this RectTransform evaluated, RectTransform target)
        {
            Vector3[] evalCorners = new Vector3[4];
            Vector3[] targetCorners = new Vector3[4];
            evaluated.GetWorldCorners(evalCorners);
            target.GetWorldCorners(targetCorners);
            return evalCorners[2].x > targetCorners[2].x;
        }
    }
}
