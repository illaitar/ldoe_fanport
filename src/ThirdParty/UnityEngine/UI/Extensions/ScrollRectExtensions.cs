// PORTED_CLASS: UnityEngine.UI.Extensions.ScrollRectExtensions
using System.Linq;

namespace UnityEngine.UI.Extensions
{
    public static class ScrollRectExtensions
    {
        // PORTED_RVA: 0x957a7c0
        public static void ScrollToTop(this ScrollRect scrollRect)
        {
            scrollRect.normalizedPosition = new Vector2(0f, 1f);
        }

        // PORTED_RVA: 0x957a7dc
        public static void ScrollToBottom(this ScrollRect scrollRect)
        {
            scrollRect.normalizedPosition = new Vector2(0f, 0f);
        }

        // PORTED_RVA: 0x957a7f8
        // PORTED_RVA: 0x957a938
        // PORTED_RVA: 0x957ac80
        private static int CountCornersVisibleFrom(this RectTransform container, RectTransform target)
        {
            Vector3[] containerCorners = new Vector3[4];
            container.GetWorldCorners(containerCorners);
            Vector3[] array = new Vector3[4];
            target.GetWorldCorners(array);
            return array.Count((Vector3 t) => IsInside(containerCorners, t));
        }

        // PORTED_RVA: 0x957a940
        private static Vector3[] GetCorners(RectTransform transform)
        {
            Vector3[] array = new Vector3[4];
            Rect rect = transform.rect;
            array[0] = new Vector3(rect.x, rect.y);
            array[1] = new Vector3(rect.x, rect.yMax);
            array[2] = new Vector3(rect.xMax, rect.yMax);
            array[3] = new Vector3(rect.xMax, rect.y);
            return array;
        }

        // PORTED_RVA: 0x957aad0
        private static bool IsInside(Vector3[] corners, Vector3 point)
        {
            if (point.x >= corners[0].x && point.y >= corners[0].y && point.x >= corners[1].x && point.y <= corners[1].y && point.x <= corners[2].x && point.y <= corners[2].y && point.x <= corners[3].x)
            {
                return point.y >= corners[3].y;
            }
            return false;
        }

        // PORTED_RVA: 0x957ab70
        private static Rect GetWorldSpaceRect(RectTransform rect)
        {
            Rect rect2 = rect.rect;
            Vector2 vector = rect.TransformPoint(rect2.center);
            Vector2 size = rect.TransformVector(rect2.size);
            return new Rect(vector.x - rect2.width * 0.5f, vector.y - rect2.height * 0.5f, size.x, size.y);
        }

        // PORTED_RVA: 0x957ac50
        public static bool IsFullyContains(this RectTransform rectTransform, RectTransform target)
        {
            return rectTransform.CountCornersVisibleFrom(target) == 4;
        }

        // PORTED_RVA: 0x957ac68
        public static bool Contains(this RectTransform rectTransform, RectTransform target)
        {
            return rectTransform.CountCornersVisibleFrom(target) > 0;
        }
    }
}
